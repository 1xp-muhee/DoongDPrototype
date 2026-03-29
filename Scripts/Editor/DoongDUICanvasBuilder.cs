#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using DoongD.UI;
using DoongD.Core;
using DoongD.Battle;
using DoongD.MainNest;
using DoongD.OutsideAction;

namespace DoongD.EditorTools
{
    public static class DoongDUICanvasBuilder
    {
        [MenuItem("DoongD/Generate/Battle UI Canvas")]
        public static void GenerateBattleUICanvas()
        {
            var canvas = CreateCanvas("DoongD_BattleCanvas");
            var sceneLoader = Object.FindObjectOfType<PrototypeSceneLoader>();
            var battleManager = Object.FindObjectOfType<BattleManager>();

            var resultPanel = CreatePanel(canvas.transform, "BattleResultPanel", new Vector2(320, 220), new Vector2(0.78f, 0.72f));
            var title = CreateText(resultPanel.transform, "Title", "Victory - Wave", 20, TextAnchor.UpperLeft, new Vector2(0, -10), new Vector2(280, 30));
            var detail = CreateText(resultPanel.transform, "Detail", "Rounds / Survivors / Summary", 16, TextAnchor.UpperLeft, new Vector2(0, -60), new Vector2(280, 100));
            var delta = CreateText(resultPanel.transform, "Delta", "Gold +10 | Food 0 | Fear 0", 16, TextAnchor.UpperLeft, new Vector2(0, -150), new Vector2(280, 30));
            var next = CreateText(resultPanel.transform, "NextWave", "Next Wave", 16, TextAnchor.UpperLeft, new Vector2(0, -185), new Vector2(280, 30));
            var replay = CreateButton(resultPanel.transform, "ReplayButton", "Replay", new Vector2(-90, -250));
            var outside = CreateButton(resultPanel.transform, "OutsideButton", "Outside", new Vector2(0, -250));
            var back = CreateButton(resultPanel.transform, "BackButton", "MainNest", new Vector2(90, -250));

            var presenter = resultPanel.GetComponent<BattleResultCanvasPresenter>() ?? resultPanel.AddComponent<BattleResultCanvasPresenter>();
            presenter.battleManager = battleManager;
            presenter.sceneLoader = sceneLoader;
            presenter.root = resultPanel;
            presenter.titleText = title;
            presenter.detailText = detail;
            presenter.resourceDeltaText = delta;
            presenter.nextWaveText = next;
            presenter.replayButton = replay;
            presenter.outsideActionButton = outside;
            presenter.returnButton = back;

            Selection.activeGameObject = canvas;
        }

        [MenuItem("DoongD/Generate/Ending UI Canvas")]
        public static void GenerateEndingUICanvas()
        {
            var canvas = CreateCanvas("DoongD_EndingCanvas");
            var sceneLoader = Object.FindObjectOfType<PrototypeSceneLoader>();
            var panel = CreatePanel(canvas.transform, "EndingPanel", new Vector2(320, 200), new Vector2(0.78f, 0.32f));
            var title = CreateText(panel.transform, "Title", "Ending Title", 22, TextAnchor.UpperLeft, new Vector2(0, -10), new Vector2(280, 30));
            var summary = CreateText(panel.transform, "Summary", "Ending Summary", 16, TextAnchor.UpperLeft, new Vector2(0, -55), new Vector2(280, 70));
            var stats = CreateText(panel.transform, "Stats", "Run / Wave / Resources", 16, TextAnchor.UpperLeft, new Vector2(0, -130), new Vector2(280, 55));
            var nextRun = CreateButton(panel.transform, "NextRunButton", "Next Run", new Vector2(-60, -210));
            var mainNest = CreateButton(panel.transform, "MainNestButton", "MainNest", new Vector2(60, -210));

            var presenter = panel.GetComponent<EndingCanvasPresenter>() ?? panel.AddComponent<EndingCanvasPresenter>();
            presenter.sceneLoader = sceneLoader;
            presenter.root = panel;
            presenter.titleText = title;
            presenter.summaryText = summary;
            presenter.statsText = stats;
            presenter.nextRunButton = nextRun;
            presenter.mainNestButton = mainNest;

            Selection.activeGameObject = canvas;
        }

        [MenuItem("DoongD/Generate/Flow UI Canvas")]
        public static void GenerateFlowUICanvas()
        {
            var canvas = CreateCanvas("DoongD_FlowCanvas");
            var sceneLoader = Object.FindObjectOfType<PrototypeSceneLoader>();
            var battleManager = Object.FindObjectOfType<BattleManager>();
            var nestState = Object.FindObjectOfType<MainNestState>();

            var panel = CreatePanel(canvas.transform, "FlowPanel", new Vector2(420, 180), new Vector2(0.22f, 0.15f));
            var status = CreateText(panel.transform, "Status", "Run / Wave / Resources", 16, TextAnchor.UpperLeft, new Vector2(0, -15), new Vector2(360, 70));
            var main = CreateButton(panel.transform, "MainNestButton", "MainNest", new Vector2(-120, -105));
            var outside = CreateButton(panel.transform, "OutsideActionButton", "Outside", new Vector2(0, -105));
            var battle = CreateButton(panel.transform, "BattleButton", "Battle", new Vector2(120, -105));
            var revenue = CreateButton(panel.transform, "RevenueButton", "Revenue", new Vector2(-120, -145));
            var refresh = CreateButton(panel.transform, "RefreshBattleButton", "Refresh", new Vector2(0, -145));
            var run = CreateButton(panel.transform, "RunToEndButton", "Run", new Vector2(120, -145));
            var reset = CreateButton(panel.transform, "ResetRunButton", "Reset Run", new Vector2(0, -185));

            var presenter = panel.GetComponent<PrototypeFlowCanvasPresenter>() ?? panel.AddComponent<PrototypeFlowCanvasPresenter>();
            presenter.sceneLoader = sceneLoader;
            presenter.nestState = nestState;
            presenter.battleManager = battleManager;
            presenter.statusText = status;
            presenter.mainNestButton = main;
            presenter.outsideActionButton = outside;
            presenter.battleButton = battle;
            presenter.revenueButton = revenue;
            presenter.refreshBattleButton = refresh;
            presenter.runToEndButton = run;
            presenter.resetRunButton = reset;

            Selection.activeGameObject = canvas;
        }

        [MenuItem("DoongD/Generate/MainNest UI Canvas")]
        public static void GenerateMainNestUICanvas()
        {
            var canvas = CreateCanvas("DoongD_MainNestCanvas");
            var sceneLoader = Object.FindObjectOfType<PrototypeSceneLoader>();
            var nestState = Object.FindObjectOfType<MainNestState>();

            var panel = CreatePanel(canvas.transform, "MainNestPanel", new Vector2(420, 180), new Vector2(0.22f, 0.78f));
            var status = CreateText(panel.transform, "Status", "MainNest status", 16, TextAnchor.UpperLeft, new Vector2(0, -15), new Vector2(360, 90));
            var battle = CreateButton(panel.transform, "GoBattleButton", "Battle", new Vector2(-80, -140));
            var outside = CreateButton(panel.transform, "GoOutsideButton", "Outside", new Vector2(40, -140));
            var endTurn = CreateButton(panel.transform, "EndTurnButton", "Revenue", new Vector2(160, -140));

            var presenter = panel.GetComponent<MainNestCanvasPresenter>() ?? panel.AddComponent<MainNestCanvasPresenter>();
            presenter.sceneLoader = sceneLoader;
            presenter.nestState = nestState;
            presenter.statusText = status;
            presenter.goBattleButton = battle;
            presenter.goOutsideActionButton = outside;
            presenter.endTurnButton = endTurn;

            Selection.activeGameObject = canvas;
        }

        [MenuItem("DoongD/Generate/OutsideAction UI Canvas")]
        public static void GenerateOutsideActionUICanvas()
        {
            var canvas = CreateCanvas("DoongD_OutsideActionCanvas");
            var sceneLoader = Object.FindObjectOfType<PrototypeSceneLoader>();
            var outsideAction = Object.FindObjectOfType<OutsideActionController>();

            var panel = CreatePanel(canvas.transform, "OutsideActionPanel", new Vector2(460, 220), new Vector2(0.22f, 0.75f));
            var status = CreateText(panel.transform, "Status", "OutsideAction status", 16, TextAnchor.UpperLeft, new Vector2(0, -15), new Vector2(390, 90));
            var precision = CreateButton(panel.transform, "PrecisionButton", "Precision", new Vector2(-140, -145));
            var strong = CreateButton(panel.transform, "StrongButton", "Strong", new Vector2(-20, -145));
            var threaten = CreateButton(panel.transform, "ThreatenButton", "Threaten", new Vector2(100, -145));
            var retreat = CreateButton(panel.transform, "RetreatButton", "Retreat", new Vector2(220, -145));
            var battle = CreateButton(panel.transform, "GoBattleButton", "Battle", new Vector2(-60, -185));
            var main = CreateButton(panel.transform, "GoMainNestButton", "MainNest", new Vector2(60, -185));

            var presenter = panel.GetComponent<OutsideActionCanvasPresenter>() ?? panel.AddComponent<OutsideActionCanvasPresenter>();
            presenter.sceneLoader = sceneLoader;
            presenter.outsideAction = outsideAction;
            presenter.statusText = status;
            presenter.precisionBreathButton = precision;
            presenter.strongBreathButton = strong;
            presenter.threatenButton = threaten;
            presenter.retreatButton = retreat;
            presenter.goBattleButton = battle;
            presenter.goMainNestButton = main;

            Selection.activeGameObject = canvas;
        }

        private static GameObject CreateCanvas(string name)
        {
            var existing = GameObject.Find(name);
            if (existing != null) return existing;

            var canvasGo = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            return canvasGo;
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 anchor)
        {
            var existing = parent.Find(name);
            if (existing != null) return existing.gameObject;
            var go = new GameObject(name, typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.65f);
            return go;
        }

        private static Text CreateText(Transform parent, string name, string value, int fontSize, TextAnchor align, Vector2 pos, Vector2 size)
        {
            var existing = parent.Find(name);
            if (existing != null) return existing.GetComponent<Text>();
            var go = new GameObject(name, typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = value;
            text.fontSize = fontSize;
            text.alignment = align;
            text.color = Color.white;
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = pos;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 pos)
        {
            var existing = parent.Find(name);
            if (existing != null) return existing.GetComponent<Button>();
            var go = new GameObject(name, typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0.85f);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(100, 32);
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = pos;

            var text = CreateText(go.transform, "Label", label, 14, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(100, 32));
            text.color = Color.black;
            return go.GetComponent<Button>();
        }
    }
}
#endif
