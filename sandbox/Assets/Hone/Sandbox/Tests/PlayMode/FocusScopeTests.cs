#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using Hone.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Hone.Sandbox.Tests
{
    // Hone.Sandbox.UI を参照すると、namespace Hone の中の Button は Hone.Button を指す。ここの Button は Unity 標準のもの
    using Button = UnityEngine.UIElements.Button;

    // Editor で実行する前提（PanelSettings と UXML を AssetDatabase から読む）。
    // 移動は NavigationMoveEvent を SendEvent で送る。入力層（Input System、EventSystem）を通らないので、EventSystem の有無ではテストを分けない。
    // EventSystem の有無による入力経路の差は、sandbox の Experiments/FocusTrap（FocusTrap.unity と FocusTrapEventSystem.unity）で Player を使って確かめている。
    // フォーカスの変更は非同期なので、Focus() や SendEvent のあとは 1 frame 進めてから focusedElement を読む
    public class FocusScopeTests
    {
        const string PanelSettingsPath = "Assets/Hone/Sandbox/PanelSettings.asset";
        const string WorldSpacePanelSettingsPath = "Assets/Hone/Sandbox/WorldSpacePanelSettings.asset";
        const string UxmlPath = "Assets/Hone/Sandbox/Sandbox.uxml";
        const int MaxWaitFrames = 60;

        // out-top / scope(in-1, in-2, in-3) / out-bottom を縦に並べる。全部同じ幅なので Up / Down は必ず重なる
        class Fixture
        {
            public VisualElement Root;
            public Button OutTop;
            public FocusScope Scope;
            public Button In1;
            public Button In2;
            public Button In3;
            public Button OutBottom;

            public IPanel Panel => Root.panel;
            public Focusable Focused => Panel.focusController.focusedElement;
        }

        readonly List<Object> m_Created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var obj in m_Created)
                Object.Destroy(obj);
            m_Created.Clear();
        }

        // PanelRenderer を 1 つ作り、UI が読み込まれたら root を返す。
        // PanelSettings の複製ごとに別の panel になる。同じ asset を共有すると panel とそのフォーカスの状態がテスト間で残る。
        // World Space は WorldSpacePanelSettings.asset を使い、PanelRenderer を worldSpaceSizeMode = Fixed の 1920×1080 にする。
        // asset の Render Mode が worldSpace と食い違っていたら落とす（World Space のテストが Screen Space の panel で黙って通らないように）
        IEnumerator CreatePanel(Action<VisualElement> onReady, bool worldSpace = false)
        {
            var path = worldSpace ? WorldSpacePanelSettingsPath : PanelSettingsPath;
            var source = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            Assert.IsNotNull(source, $"{path} was not found");
            Assert.AreEqual(worldSpace ? PanelRenderMode.WorldSpace : PanelRenderMode.ScreenSpaceOverlay, source.renderMode, $"{path} has an unexpected render mode");
            var panelSettings = Object.Instantiate(source);
            m_Created.Add(panelSettings);
            var go = new GameObject("FocusScopeTests");
            m_Created.Add(go);
            go.SetActive(false);
            var panelRenderer = go.AddComponent<PanelRenderer>();
            panelRenderer.panelSettings = panelSettings;
            panelRenderer.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UxmlPath);
            if (worldSpace)
            {
                panelRenderer.worldSpaceSizeMode = WorldSpaceSizeMode.Fixed;
                panelRenderer.worldSpaceSize = new Vector2(1920, 1080);
            }
            VisualElement root = null;
            panelRenderer.RegisterUIReloadCallback((renderer, element, version) => root = element);
            go.SetActive(true);

            var frames = 0;
            while ((root == null || root.panel == null) && frames < MaxWaitFrames)
            {
                frames++;
                yield return null;
            }
            Assert.IsNotNull(root?.panel, $"panel was not ready within {MaxWaitFrames} frames");
            onReady(root);
        }

        // layout が済んで worldBound が使えるまで待つ
        static IEnumerator WaitForLayout(params VisualElement[] elements)
        {
            var frames = 0;
            while (frames < MaxWaitFrames && Array.Exists(elements, e => !(e.worldBound.height > 0)))
            {
                frames++;
                yield return null;
            }
            foreach (var e in elements)
                Assert.Greater(e.worldBound.height, 0f, $"{e.name} was not laid out within {MaxWaitFrames} frames");
        }

        // autoFocus の既定は false にする。true だと attach の時点でフォーカスが動き、Activate() を検証するテストが Activate() 無しでも通ってしまう
        IEnumerator BuildFixture(Action<Fixture> onReady, bool trap = true, bool autoFocus = false, bool worldSpace = false)
        {
            var f = new Fixture();
            yield return CreatePanel(r => f.Root = r, worldSpace);
            f.OutTop = new Button { name = "out-top", text = "out-top" };
            f.Scope = new FocusScope { name = "scope", trap = trap, autoFocus = autoFocus };
            f.In1 = new Button { name = "in-1", text = "in-1" };
            f.In2 = new Button { name = "in-2", text = "in-2" };
            f.In3 = new Button { name = "in-3", text = "in-3" };
            f.OutBottom = new Button { name = "out-bottom", text = "out-bottom" };
            f.Scope.Add(f.In1);
            f.Scope.Add(f.In2);
            f.Scope.Add(f.In3);
            f.Root.Add(f.OutTop);
            f.Root.Add(f.Scope);
            f.Root.Add(f.OutBottom);
            yield return WaitForLayout(f.OutTop, f.In1, f.In2, f.In3, f.OutBottom);
            if (worldSpace)
                Assert.AreEqual(new Vector2(1920, 1080), f.Root.layout.size, "the World Space root is not 1920x1080");
            onReady(f);
        }

        static void SendMove(VisualElement target, NavigationMoveEvent.Direction direction)
        {
            using (var evt = NavigationMoveEvent.GetPooled(direction))
            {
                evt.target = target;
                target.SendEvent(evt);
            }
        }

        // 要素にフォーカスを当て、確定するまで待つ
        static IEnumerator FocusAndWait(Fixture f, VisualElement element)
        {
            element.Focus();
            yield return null;
            Assert.AreSame(element, f.Focused, $"could not focus {element.name}");
        }

        // 端の要素から外側へ押しても scope の中に留まる。フォーカスが一度も外へ出ない（FocusOut が起きない）ことも見る
        [UnityTest]
        public IEnumerator Trap_AtEdge_StaysInScope()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            var focusOuts = 0;
            f.Root.RegisterCallback<FocusOutEvent>(evt => focusOuts++, TrickleDown.TrickleDown);

            yield return FocusAndWait(f, f.In3);
            focusOuts = 0;
            SendMove(f.In3, NavigationMoveEvent.Direction.Down);
            yield return null;
            Assert.AreSame(f.In3, f.Focused, "Down from the last element must not leave the scope");
            Assert.AreEqual(0, focusOuts, "the focus must not move at all");

            // handler が生きていて、逆方向には動くこと
            SendMove(f.In3, NavigationMoveEvent.Direction.Up);
            yield return null;
            Assert.AreSame(f.In2, f.Focused);

            yield return FocusAndWait(f, f.In1);
            focusOuts = 0;
            SendMove(f.In1, NavigationMoveEvent.Direction.Up);
            yield return null;
            Assert.AreSame(f.In1, f.Focused, "Up from the first element must not leave the scope");
            Assert.AreEqual(0, focusOuts, "the focus must not move at all");
        }

        // scope を contentContainer にした要素。Add() した子の parent（論理上の親）はこの要素になり、scope を飛ばす
        class ScopeHost : VisualElement
        {
            public readonly FocusScope Scope = new FocusScope { name = "hosted-scope", trap = true, autoFocus = false };
            public override VisualElement contentContainer => Scope;
            public ScopeHost() => hierarchy.Add(Scope);
        }

        // scope が他の要素の contentContainer でも、その要素に Add() した子から外側へ押して scope の中に留まる
        [UnityTest]
        public IEnumerator Trap_AsContentContainer_StaysInScope()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            var host = new ScopeHost();
            var inner1 = new Button { name = "hosted-1", text = "hosted-1" };
            var inner2 = new Button { name = "hosted-2", text = "hosted-2" };
            host.Add(inner1);
            host.Add(inner2);
            // out-top の下、scope の上に置く。既定のナビなら hosted-1 から Up / Previous で out-top へ、hosted-2 から Down / Next で scope の in-1 へ出る
            f.Root.Insert(1, host);
            yield return WaitForLayout(inner1, inner2);
            Assert.AreSame(host, inner1.parent, "the logical parent must skip the scope for this test to mean anything");

            yield return FocusAndWait(f, inner1);
            foreach (var direction in new[] { NavigationMoveEvent.Direction.Up, NavigationMoveEvent.Direction.Previous })
            {
                SendMove(inner1, direction);
                yield return null;
                Assert.AreSame(inner1, f.Focused, $"{direction} from the first element must not leave the scope");
            }

            yield return FocusAndWait(f, inner2);
            foreach (var direction in new[] { NavigationMoveEvent.Direction.Down, NavigationMoveEvent.Direction.Next })
            {
                SendMove(inner2, direction);
                yield return null;
                Assert.AreSame(inner2, f.Focused, $"{direction} from the last element must not leave the scope");
            }

            // handler が生きていて、中では動くこと
            SendMove(inner2, NavigationMoveEvent.Direction.Up);
            yield return null;
            Assert.AreSame(inner1, f.Focused);
        }

        [UnityTest]
        public IEnumerator Trap_WithNeighbor_MovesToNeighbor()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);

            yield return FocusAndWait(f, f.In1);
            SendMove(f.In1, NavigationMoveEvent.Direction.Down);
            yield return null;
            Assert.AreSame(f.In2, f.Focused);

            SendMove(f.In2, NavigationMoveEvent.Direction.Up);
            yield return null;
            Assert.AreSame(f.In1, f.Focused);
        }

        // 横並び。Left / Right で隣へ移り、端では留まる
        [UnityTest]
        public IEnumerator Trap_Row_LeftAndRight()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            f.Scope.style.flexDirection = FlexDirection.Row;
            var frames = 0;
            while (frames < MaxWaitFrames && !(f.In1.worldBound.xMax <= f.In2.worldBound.xMin && f.In2.worldBound.xMax <= f.In3.worldBound.xMin))
            {
                frames++;
                yield return null;
            }
            Assert.Less(frames, MaxWaitFrames, "the scope was not laid out as a row");

            yield return FocusAndWait(f, f.In1);
            SendMove(f.In1, NavigationMoveEvent.Direction.Right);
            yield return null;
            Assert.AreSame(f.In2, f.Focused);

            SendMove(f.In2, NavigationMoveEvent.Direction.Left);
            yield return null;
            Assert.AreSame(f.In1, f.Focused);

            SendMove(f.In1, NavigationMoveEvent.Direction.Left);
            yield return null;
            Assert.AreSame(f.In1, f.Focused, "Left from the first element must not leave the scope");

            yield return FocusAndWait(f, f.In3);
            SendMove(f.In3, NavigationMoveEvent.Direction.Right);
            yield return null;
            Assert.AreSame(f.In3, f.Focused, "Right from the last element must not leave the scope");
        }

        // World Space の panel では worldBound が world 単位（100 px = 1）で y が上向き（6000.7.0f1 で実測）。
        // worldBound のまま比べると、FocusScope の DirectionEpsilon の 1 が 100 px に当たる。
        // 中心の間隔が 100 px より小さい縦の並びで、Down / Up が下と上の要素へ移る
        [UnityTest]
        public IEnumerator Trap_WorldSpace_UpAndDown()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, worldSpace: true);
            AssertCenterSpacing(f, wide: false);

            yield return MoveThrough(f, NavigationMoveEvent.Direction.Down, NavigationMoveEvent.Direction.Up);
        }

        // 中心の間隔が 100 px より広くても、上下が逆にならない
        [UnityTest]
        public IEnumerator Trap_WorldSpace_WideSpacing_UpAndDown()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, worldSpace: true);
            foreach (var button in new[] { f.In1, f.In2, f.In3 })
                button.style.height = 150;
            var frames = 0;
            while (frames < MaxWaitFrames && f.In3.layout.height < 150)
            {
                frames++;
                yield return null;
            }
            Assert.Less(frames, MaxWaitFrames, "the buttons were not laid out at the new height");
            AssertCenterSpacing(f, wide: true);

            yield return MoveThrough(f, NavigationMoveEvent.Direction.Down, NavigationMoveEvent.Direction.Up);

            // 下に out-bottom があっても scope の中に留まる
            yield return FocusAndWait(f, f.In3);
            SendMove(f.In3, NavigationMoveEvent.Direction.Down);
            yield return null;
            Assert.AreSame(f.In3, f.Focused, "Down from the last element must not leave the scope");
        }

        // 中心の間隔が 100 px より小さい横の並びで、Right / Left が右と左の要素へ移る
        [UnityTest]
        public IEnumerator Trap_WorldSpace_LeftAndRight()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, worldSpace: true);
            f.Scope.style.flexDirection = FlexDirection.Row;
            foreach (var button in new[] { f.In1, f.In2, f.In3 })
                button.style.width = 60;
            var frames = 0;
            while (frames < MaxWaitFrames && !(f.In1.layout.xMax <= f.In2.layout.xMin && f.In2.layout.xMax <= f.In3.layout.xMin))
            {
                frames++;
                yield return null;
            }
            Assert.Less(frames, MaxWaitFrames, "the scope was not laid out as a row");
            AssertCenterSpacing(f, wide: false);

            yield return MoveThrough(f, NavigationMoveEvent.Direction.Right, NavigationMoveEvent.Direction.Left);
        }

        // World Space の panel で、隣り合う Button の中心の間隔が前提どおりであること。wide なら 100 px（worldBound の 1）より広く、そうでなければ狭い。
        // 縦の並びでは、worldBound の y が上向きであることも見る
        static void AssertCenterSpacing(Fixture f, bool wide)
        {
            foreach (var (a, b) in new[] { (f.In1, f.In2), (f.In2, f.In3) })
            {
                var layoutSpacing = Vector2.Distance(a.layout.center, b.layout.center);
                var worldSpacing = Vector2.Distance(a.worldBound.center, b.worldBound.center);
                Assert.AreEqual(wide, layoutSpacing > 100f, $"unexpected center spacing between {a.name} and {b.name}: {layoutSpacing}px");
                Assert.AreEqual(wide, worldSpacing > 1f, $"unexpected worldBound spacing between {a.name} and {b.name}: {worldSpacing}");
                if (a.layout.y < b.layout.y)
                    Assert.Greater(a.worldBound.center.y, b.worldBound.center.y, "worldBound is expected to be y-up");
            }
        }

        // in-2 から backward で in-1 へ移り、forward で in-3 まで進んで、backward で in-2 へ戻る
        static IEnumerator MoveThrough(Fixture f, NavigationMoveEvent.Direction forward, NavigationMoveEvent.Direction backward)
        {
            // 中央から backward で 1 つ目へ。逆向きに判定していると 3 つ目へ移る
            yield return FocusAndWait(f, f.In2);
            SendMove(f.In2, backward);
            yield return null;
            Assert.AreSame(f.In1, f.Focused, $"{backward} from in-2");

            foreach (var (from, direction, to) in new[] { (f.In1, forward, f.In2), (f.In2, forward, f.In3), (f.In3, backward, f.In2) })
            {
                SendMove(from, direction);
                yield return null;
                Assert.AreSame(to, f.Focused, $"{direction} from {from.name}");
            }
        }

        // Next / Previous は DFS 順で前後に動き、端では折り返さない
        [UnityTest]
        public IEnumerator Trap_NextAndPrevious_FollowOrderWithoutWrapping()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);

            yield return FocusAndWait(f, f.In1);
            SendMove(f.In1, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.AreSame(f.In2, f.Focused);

            SendMove(f.In2, NavigationMoveEvent.Direction.Previous);
            yield return null;
            Assert.AreSame(f.In1, f.Focused);

            SendMove(f.In1, NavigationMoveEvent.Direction.Previous);
            yield return null;
            Assert.AreSame(f.In1, f.Focused, "Previous from the first element must not wrap");

            yield return FocusAndWait(f, f.In3);
            SendMove(f.In3, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.AreSame(f.In3, f.Focused, "Next from the last element must not wrap");
        }

        [UnityTest]
        public IEnumerator Trap_DirectionNone_DoesNotMove()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);

            yield return FocusAndWait(f, f.In2);
            SendMove(f.In2, NavigationMoveEvent.Direction.None);
            yield return null;

            Assert.AreSame(f.In2, f.Focused);
        }

        // 候補の条件（enabledInHierarchy、display）。無効な要素と隠れた要素は飛ばす
        [UnityTest]
        public IEnumerator Trap_SkipsDisabledAndHiddenElements()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            var hidden = new Button { name = "hidden", text = "hidden" };
            f.Scope.Insert(1, hidden);
            hidden.style.display = DisplayStyle.None;
            f.In2.SetEnabled(false);
            // display の変更が resolvedStyle に反映されるまで待つ
            yield return null;
            Assert.AreEqual(DisplayStyle.None, hidden.resolvedStyle.display);

            yield return FocusAndWait(f, f.In1);
            SendMove(f.In1, NavigationMoveEvent.Direction.Next);
            yield return null;

            Assert.AreSame(f.In3, f.Focused);
        }

        // delegatesFocus の TextField は全体で 1 つの候補。内側の要素も候補にすると、Next / Previous が TextField の中で止まる。
        // TextField に Focus() したときの focusedElement は TextField 自身になる（6000.7.0b2 で実測）
        [UnityTest]
        public IEnumerator Trap_TextField_NextAndPreviousPassThrough()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            var textField = new TextField { name = "text" };
            f.Scope.Insert(1, textField);
            yield return WaitForLayout(f.In1, f.In2, textField);

            yield return FocusAndWait(f, f.In1);
            SendMove(f.In1, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.AreSame(textField, f.Focused);

            SendMove((VisualElement)f.Focused, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.AreSame(f.In2, f.Focused, "Next must leave the TextField");

            SendMove(f.In2, NavigationMoveEvent.Direction.Previous);
            yield return null;
            Assert.AreSame(textField, f.Focused);

            SendMove((VisualElement)f.Focused, NavigationMoveEvent.Direction.Previous);
            yield return null;
            Assert.AreSame(f.In1, f.Focused, "Previous must leave the TextField");
        }

        // Foldout は delegatesFocus だが、contentContainer の子は候補に入る（既定のナビと同じく中のボタンにも止まる）
        [UnityTest]
        public IEnumerator Trap_Foldout_ContentIsReachable()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            var foldout = new Foldout { name = "foldout", text = "foldout" };
            var inner = new Button { name = "inner", text = "inner" };
            foldout.Add(inner);
            f.Scope.Insert(1, foldout);
            yield return WaitForLayout(f.In1, inner, f.In2);

            // Foldout に Focus() すると、focusedElement は Foldout の中の Toggle になる
            yield return FocusAndWait(f, f.In1);
            SendMove(f.In1, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.IsTrue(foldout.Contains((VisualElement)f.Focused) && f.Focused != inner, "Next from in-1 must focus the foldout header");

            SendMove((VisualElement)f.Focused, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.AreSame(inner, f.Focused);

            SendMove(inner, NavigationMoveEvent.Direction.Next);
            yield return null;
            Assert.AreSame(f.In2, f.Focused);
        }

        // 入れ子の scope。target を含む最も内側の trap が処理する（外側が先に動かさない）
        [UnityTest]
        public IEnumerator Trap_Nested_InnermostHandlesMove()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            var inner = new FocusScope { name = "inner", trap = true, autoFocus = false };
            var i1 = new Button { name = "i-1", text = "i-1" };
            var i2 = new Button { name = "i-2", text = "i-2" };
            inner.Add(i1);
            inner.Add(i2);
            f.Scope.Insert(1, inner);
            yield return WaitForLayout(i1, i2);

            yield return FocusAndWait(f, i2);
            SendMove(i2, NavigationMoveEvent.Direction.Down);
            yield return null;
            Assert.AreSame(i2, f.Focused, "the inner trap must keep the focus even though the outer scope has an element below");

            // 内側が trap でなければ外側が処理する
            inner.trap = false;
            SendMove(i2, NavigationMoveEvent.Direction.Down);
            yield return null;
            Assert.AreSame(f.In2, f.Focused);
        }

        // trap は scope の中にあるフォーカスにだけ効く。外にあるフォーカスは既定のナビで中へ入れる
        [UnityTest]
        public IEnumerator Trap_FocusOutsideScope_DefaultNavigationEnters()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);

            yield return FocusAndWait(f, f.OutTop);
            SendMove(f.OutTop, NavigationMoveEvent.Direction.Down);
            yield return null;

            Assert.AreSame(f.In1, f.Focused);
        }

        [UnityTest]
        public IEnumerator Activate_FocusesFirstFocusableDescendant()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, trap: false);
            f.Scope.autoFocus = true;
            yield return FocusAndWait(f, f.OutTop);

            f.Scope.Activate();
            yield return null;

            Assert.AreSame(f.In1, f.Focused);
        }

        [UnityTest]
        public IEnumerator Activate_AutoFocusFalse_DoesNotMoveFocus()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            yield return FocusAndWait(f, f.OutTop);

            f.Scope.Activate();
            yield return null;

            Assert.AreSame(f.OutTop, f.Focused);
        }

        // panel に attach される前は focusController が無い
        [Test]
        public void Activate_BeforeAttach_DoesNotThrow()
        {
            var scope = new FocusScope { name = "detached" };
            scope.Add(new Button { name = "d-1", text = "d-1" });

            Assert.IsNull(scope.panel);
            Assert.DoesNotThrow(() => scope.Activate());
            Assert.DoesNotThrow(() => scope.Deactivate());
        }

        [UnityTest]
        public IEnumerator FocusFirst_FocusesFirstFocusableDescendant()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            yield return FocusAndWait(f, f.OutTop);

            f.Scope.FocusFirst();
            yield return null;

            Assert.AreSame(f.In1, f.Focused);
        }

        // panel に attach された時も autoFocus に従う
        [UnityTest]
        public IEnumerator AttachToPanel_AutoFocus_FocusesFirstDescendant()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            yield return FocusAndWait(f, f.OutTop);
            var scope = new FocusScope { name = "attached" };
            var a1 = new Button { name = "a-1", text = "a-1" };
            var a2 = new Button { name = "a-2", text = "a-2" };
            scope.Add(a1);
            scope.Add(a2);

            f.Root.Add(scope);
            yield return null;

            Assert.AreSame(a1, f.Focused);
        }

        // attach の自動 Activate が記憶した要素へ Deactivate で戻る
        [UnityTest]
        public IEnumerator AttachToPanel_ThenDeactivate_RestoresPreviousFocus()
        {
            yield return AttachThenDeactivate(activateAgain: false);
        }

        // Dialog が attach のあとにさらに Activate() を重ねても、戻る先は変わらない
        [UnityTest]
        public IEnumerator AttachToPanel_ThenActivateAndDeactivate_RestoresPreviousFocus()
        {
            yield return AttachThenDeactivate(activateAgain: true);
        }

        IEnumerator AttachThenDeactivate(bool activateAgain)
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            yield return FocusAndWait(f, f.OutBottom);
            var scope = new FocusScope { name = "attached" };
            var a1 = new Button { name = "a-1", text = "a-1" };
            scope.Add(a1);

            f.Root.Add(scope);
            yield return null;
            Assert.AreSame(a1, f.Focused);
            if (activateAgain)
            {
                scope.Activate();
                yield return null;
            }

            scope.Deactivate();
            yield return null;

            Assert.AreSame(f.OutBottom, f.Focused);
        }

        [UnityTest]
        public IEnumerator Deactivate_RestoresPreviousFocus()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, autoFocus: true);
            yield return FocusAndWait(f, f.OutBottom);

            f.Scope.Activate();
            yield return null;
            Assert.AreSame(f.In1, f.Focused);

            f.Scope.Deactivate();
            yield return null;

            Assert.AreSame(f.OutBottom, f.Focused);
        }

        // Activate を二度呼んでも、scope の中へ移ったあとの要素を「元の要素」にしない
        [UnityTest]
        public IEnumerator Activate_CalledTwice_KeepsOriginalElement()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, autoFocus: true);
            yield return FocusAndWait(f, f.OutBottom);

            f.Scope.Activate();
            yield return null;
            f.Scope.Activate();
            yield return null;
            f.Scope.Deactivate();
            yield return null;

            Assert.AreSame(f.OutBottom, f.Focused);
        }

        // Activate 時点でフォーカスが無ければ、前回の Activate で記憶した要素を残さない（Deactivate を呼ばずに Activate し直した場合）
        [UnityTest]
        public IEnumerator Activate_WithoutFocus_ForgetsPreviousElement()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, autoFocus: true);
            yield return FocusAndWait(f, f.OutBottom);
            f.Scope.Activate();
            yield return null;
            Assert.AreSame(f.In1, f.Focused);

            yield return FocusAndWait(f, f.OutTop);
            f.OutTop.Blur();
            yield return null;
            Assert.IsNull(f.Focused);
            f.Scope.Activate();
            yield return null;
            Assert.AreSame(f.In1, f.Focused);

            f.Scope.Deactivate();
            yield return null;

            Assert.AreSame(f.In1, f.Focused, "the element remembered by the earlier Activate must not be restored");
        }

        [UnityTest]
        public IEnumerator Deactivate_PreviousDetached_DoesNotThrow()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, autoFocus: true);
            yield return FocusAndWait(f, f.OutBottom);
            f.Scope.Activate();
            yield return null;
            f.OutBottom.RemoveFromHierarchy();
            yield return null;

            Assert.DoesNotThrow(() => f.Scope.Deactivate());
            yield return null;

            Assert.AreSame(f.In1, f.Focused, "nothing to restore, so the focus stays where it was");
        }

        // 元の要素が panel 上にあっても、focusable でなくなっていれば戻さない
        [UnityTest]
        public IEnumerator Deactivate_PreviousDisabled_DoesNotRestore()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, autoFocus: true);
            yield return FocusAndWait(f, f.OutBottom);
            f.Scope.Activate();
            yield return null;
            f.OutBottom.SetEnabled(false);
            yield return null;

            Assert.DoesNotThrow(() => f.Scope.Deactivate());
            yield return null;

            Assert.AreSame(f.In1, f.Focused);
        }

        [UnityTest]
        public IEnumerator Deactivate_WithoutActivate_DoesNothing()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x);
            yield return FocusAndWait(f, f.OutTop);

            Assert.DoesNotThrow(() => f.Scope.Deactivate());
            yield return null;

            Assert.AreSame(f.OutTop, f.Focused);
        }

        // trap=false では scope の外へ出られる（既定のナビゲーション）
        [UnityTest]
        public IEnumerator NoTrap_DefaultNavigationLeavesScope()
        {
            Fixture f = null;
            yield return BuildFixture(x => f = x, trap: false);

            yield return FocusAndWait(f, f.In3);
            SendMove(f.In3, NavigationMoveEvent.Direction.Down);
            yield return null;

            Assert.AreSame(f.OutBottom, f.Focused);
        }
    }
}
#endif
