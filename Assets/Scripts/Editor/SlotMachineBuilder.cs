using SlotGame.Core;
using SlotGame.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotGame.Editor
{
    /// <summary>
    /// Builds the complete playable scene: camera, responsive canvas, cabinet,
    /// three reel columns, HUD, paytable, bonus panel and wired controls.
    /// </summary>
    public static class SlotMachineBuilder
    {
        public const string ScenePath = "Assets/Scenes/Game.unity";

        private static readonly SlotSymbol[][] PreviewColumns =
        {
            new[] { SlotSymbol.Cherry, SlotSymbol.Bell, SlotSymbol.Diamond },
            new[] { SlotSymbol.Lemon, SlotSymbol.Bar, SlotSymbol.Wild },
            new[] { SlotSymbol.Grape, SlotSymbol.Seven, SlotSymbol.Scatter },
        };

        [MenuItem("SlotGame/Build/Generate Art + Scene")]
        public static void BuildFromMenu()
        {
            SpriteFactory.GenerateAll();
            BuildScene();
        }

        public static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera();
            var canvas = UiFactory.CreateCanvas();
            var context = new BuildContext();

            BuildBackground(canvas.transform);
            BuildHeader(canvas.transform);
            BuildCabinet(canvas.transform, context);
            BuildPaytable(canvas.transform);
            BuildBonusPanel(canvas.transform);
            BuildMessage(canvas.transform, context);
            BuildControls(canvas.transform, context);
            BuildSoundButton(canvas.transform);

            var hud = canvas.gameObject.AddComponent<HudView>();
            hud.Configure(
                context.BalanceText,
                context.BetText,
                context.BetDetailText,
                context.WinText,
                context.FreeSpinsText,
                context.MultiplierText,
                context.MessageText);

            CreateController(context, hud);
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            Debug.Log("[SlotGame] SCENE_BUILD_OK");
        }

        private sealed class BuildContext
        {
            public readonly ReelView[] Reels = new ReelView[3];
            public Button SpinButton;
            public Button BetUpButton;
            public Button BetDownButton;
            public TMP_Text BalanceText;
            public TMP_Text BetText;
            public TMP_Text BetDetailText;
            public TMP_Text WinText;
            public TMP_Text FreeSpinsText;
            public TMP_Text MultiplierText;
            public TMP_Text MessageText;
        }

        private static void CreateCamera()
        {
            var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            go.tag = "MainCamera";
            go.transform.position = new Vector3(0f, 0f, -10f);

            var camera = go.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = UiFactory.Hex("05070E");
            camera.orthographic = true;
            camera.orthographicSize = 5f;
        }

        private static void BuildBackground(Transform parent)
        {
            var background = UiFactory.CreateImage("Background", parent, LoadSprite("bg"), Color.white);
            UiFactory.Stretch(background.rectTransform);

            var vignette = UiFactory.CreateImage("Vignette", parent, LoadSprite("vignette"), Color.white);
            UiFactory.Stretch(vignette.rectTransform);

            var glow = UiFactory.CreateImage("CabinetGlow", parent, LoadSprite("glow"), new Color(1f, 1f, 1f, 0.45f));
            UiFactory.Center(glow.rectTransform, new Vector2(0f, 40f), new Vector2(1500f, 980f));
        }

        private static void BuildHeader(Transform parent)
        {
            var shadow = UiFactory.CreateText("TitleShadow", parent, "GOLDEN REELS", 92f,
                new Color(0f, 0f, 0f, 0.55f), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Place(shadow.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -40f), new Vector2(1500f, 110f));

            var title = UiFactory.CreateText("Title", parent, "GOLDEN REELS", 92f,
                UiFactory.Hex("FFD86B"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -34f), new Vector2(1500f, 110f));
            title.characterSpacing = 6f;

            var subtitle = UiFactory.CreateText("Subtitle", parent,
                "5 PAYLINES   ·   WILD   ·   10 FREE SPINS   ·   x2 BONUS", 24f,
                UiFactory.Hex("9AA7C7"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Place(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -152f), new Vector2(1500f, 34f));
            subtitle.characterSpacing = 4f;
        }

        private static void BuildCabinet(Transform parent, BuildContext context)
        {
            var cabinet = UiFactory.CreateImage("Cabinet", parent, LoadSprite("panel_gold"), Color.white, sliced: true);
            UiFactory.Center(cabinet.rectTransform, new Vector2(0f, 40f), new Vector2(980f, 700f));

            var inner = UiFactory.CreateImage("InnerPanel", cabinet.transform, LoadSprite("panel"), Color.white, sliced: true);
            UiFactory.Center(inner.rectTransform, Vector2.zero, new Vector2(900f, 620f));

            BuildFreeSpinsHeader(inner.transform, context);
            BuildReels(inner.transform, context);
        }

        private static void BuildFreeSpinsHeader(Transform parent, BuildContext context)
        {
            var label = UiFactory.CreateText("FreeSpinsLabel", parent, "FREE SPINS", 20f,
                UiFactory.Hex("8A97B8"), TextAlignmentOptions.Right, FontStyles.Bold);
            UiFactory.Center(label.rectTransform, new Vector2(-150f, 272f), new Vector2(200f, 30f));

            context.FreeSpinsText = UiFactory.CreateText("FreeSpinsValue", parent, "—", 34f,
                UiFactory.Hex("FFD86B"), TextAlignmentOptions.Left, FontStyles.Bold);
            UiFactory.Center(context.FreeSpinsText.rectTransform, new Vector2(-10f, 272f), new Vector2(100f, 40f));

            var frame = UiFactory.CreateImage("MultiplierFrame", parent, LoadSprite("frame_gold"), Color.white, sliced: true);
            UiFactory.Center(frame.rectTransform, new Vector2(330f, 272f), new Vector2(120f, 48f));

            context.MultiplierText = UiFactory.CreateText("MultiplierValue", frame.transform, "x1", 26f,
                UiFactory.Hex("FFD86B"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Stretch(context.MultiplierText.rectTransform);
        }

        private static void BuildReels(Transform parent, BuildContext context)
        {
            var reelWindow = UiFactory.Create("ReelWindow", parent);
            UiFactory.Center(reelWindow, new Vector2(0f, -25f), new Vector2(744f, 560f));

            var frame = UiFactory.CreateImage("ReelFrame", reelWindow, LoadSprite("frame_gold"), Color.white, sliced: true);
            UiFactory.Stretch(frame.rectTransform);

            for (int column = 0; column < 3; column++)
            {
                var reel = UiFactory.Create("Reel" + column, reelWindow);
                UiFactory.Center(reel, new Vector2((column - 1) * 242f, 0f), new Vector2(230f, 560f));

                var view = reel.gameObject.AddComponent<ReelView>();
                var cells = new Image[3];

                for (int row = 0; row < 3; row++)
                {
                    var cell = UiFactory.CreateImage("Cell" + row, reel, LoadSprite("cell"), Color.white, sliced: true);
                    UiFactory.Center(cell.rectTransform, new Vector2(0f, 187f - row * 187f), new Vector2(230f, 175f));

                    var symbol = UiFactory.CreateImage("Symbol", cell.transform, null, Color.white);
                    UiFactory.Stretch(symbol.rectTransform, 12f, 8f, 12f, 8f);
                    symbol.preserveAspect = true;
                    symbol.sprite = LoadSprite(SymbolFileName(PreviewColumns[column][row]));

                    cells[row] = symbol;
                }

                view.Configure(cells);
                context.Reels[column] = view;
            }
        }

        private static void BuildPaytable(Transform parent)
        {
            var panel = UiFactory.CreateImage("PaytablePanel", parent, LoadSprite("panel"), Color.white, sliced: true);
            UiFactory.Center(panel.rectTransform, new Vector2(-745f, 40f), new Vector2(380f, 660f));

            var header = UiFactory.CreateText("Header", panel.transform, "PAYTABLE", 30f,
                UiFactory.Hex("FFD86B"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(header.rectTransform, new Vector2(0f, 280f), new Vector2(320f, 40f));

            var subtitle = UiFactory.CreateText("Subtitle", panel.transform, "3 OF A KIND · x LINE BET", 15f,
                UiFactory.Hex("8A97B8"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(subtitle.rectTransform, new Vector2(0f, 246f), new Vector2(320f, 24f));

            var config = SlotConfig.CreateDefault();
            float y = 202f;

            for (int index = 0; index <= (int)SlotSymbol.Wild; index++)
            {
                var symbol = (SlotSymbol)index;

                var icon = UiFactory.CreateImage("Icon" + symbol, panel.transform, LoadSprite(SymbolFileName(symbol)), Color.white);
                UiFactory.Center(icon.rectTransform, new Vector2(-132f, y), new Vector2(44f, 44f));

                var name = UiFactory.CreateText("Name" + symbol, panel.transform, DisplayName(symbol), 20f,
                    UiFactory.Hex("D8E0F5"), TextAlignmentOptions.Left);
                UiFactory.Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f),
                    new Vector2(-96f, y), new Vector2(180f, 30f));

                var pay = UiFactory.CreateText("Pay" + symbol, panel.transform, "x" + config.LinePayouts[index], 22f,
                    UiFactory.Hex("FFD86B"), TextAlignmentOptions.Right, FontStyles.Bold);
                UiFactory.Place(pay.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(1f, 0.5f),
                    new Vector2(160f, y), new Vector2(100f, 30f));

                y -= 58f;
            }

            var footer = UiFactory.CreateText("Footer", panel.transform, "WILD SUBSTITUTES FOR ALL", 14f,
                UiFactory.Hex("8A97B8"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(footer.rectTransform, new Vector2(0f, -282f), new Vector2(320f, 24f));
        }

        private static void BuildBonusPanel(Transform parent)
        {
            var panel = UiFactory.CreateImage("BonusPanel", parent, LoadSprite("panel"), Color.white, sliced: true);
            UiFactory.Center(panel.rectTransform, new Vector2(745f, 40f), new Vector2(380f, 660f));

            var header = UiFactory.CreateText("Header", panel.transform, "BONUS ROUND", 30f,
                UiFactory.Hex("FFD86B"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(header.rectTransform, new Vector2(0f, 280f), new Vector2(320f, 40f));

            var star = UiFactory.CreateImage("ScatterIcon", panel.transform, LoadSprite("symbol_scatter"), Color.white);
            UiFactory.Center(star.rectTransform, new Vector2(0f, 196f), new Vector2(96f, 96f));

            var scatter = UiFactory.CreateText("ScatterText", panel.transform, "3+ SCATTERS", 24f,
                UiFactory.Hex("FFC93C"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(scatter.rectTransform, new Vector2(0f, 126f), new Vector2(320f, 30f));

            var spins = UiFactory.CreateText("SpinsText", panel.transform, "10 FREE SPINS", 34f,
                UiFactory.Hex("FFFFFF"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(spins.rectTransform, new Vector2(0f, 78f), new Vector2(320f, 44f));

            var doubleText = UiFactory.CreateText("DoubleText", panel.transform, "ALL WINS x2", 26f,
                UiFactory.Hex("FFD86B"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(doubleText.rectTransform, new Vector2(0f, 28f), new Vector2(320f, 34f));

            var divider = UiFactory.CreateImage("Divider", panel.transform, null, UiFactory.Hex("2A3A5C"));
            UiFactory.Center(divider.rectTransform, new Vector2(0f, -6f), new Vector2(280f, 2f));

            var rules = new[]
            {
                "Wild substitutes for any symbol",
                "Scatters award free spins",
                "Free spins retrigger +5",
                "Bonus wins are doubled",
            };

            float y = -48f;
            foreach (var rule in rules)
            {
                var text = UiFactory.CreateText("Rule", panel.transform, rule, 17f,
                    UiFactory.Hex("AEB9D4"), TextAlignmentOptions.Center);
                UiFactory.Center(text.rectTransform, new Vector2(0f, y), new Vector2(330f, 26f));
                y -= 34f;
            }

            var lines = UiFactory.CreateText("Lines", panel.transform, "5 PAYLINES · 3 REELS", 18f,
                UiFactory.Hex("8A97B8"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(lines.rectTransform, new Vector2(0f, -240f), new Vector2(320f, 26f));

            var hint = UiFactory.CreateText("Hint", panel.transform, "SPACE or SPIN to play", 16f,
                UiFactory.Hex("6C7A9C"), TextAlignmentOptions.Center);
            UiFactory.Center(hint.rectTransform, new Vector2(0f, -276f), new Vector2(320f, 24f));
        }

        private static void BuildMessage(Transform parent, BuildContext context)
        {
            context.MessageText = UiFactory.CreateText("Message", parent, "Press SPIN to play", 30f,
                UiFactory.Hex("D8E0F5"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(context.MessageText.rectTransform, new Vector2(0f, -345f), new Vector2(1400f, 44f));
        }

        private static void BuildControls(Transform parent, BuildContext context)
        {
            var controls = UiFactory.Create("Controls", parent);
            UiFactory.Place(controls, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 20f), new Vector2(1920f, 150f));

            var layout = controls.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 18f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var balancePanel = UiFactory.CreateImage("BalancePanel", controls, LoadSprite("panel"), Color.white, sliced: true);
            AddStatPanel(balancePanel.rectTransform, "BALANCE", UiFactory.Hex("FFFFFF"), out context.BalanceText);

            context.BetDownButton = UiFactory.CreateButton("BetDownButton", controls, LoadSprite("button_dark"),
                Color.white, "-", 38f, UiFactory.Hex("D8E0F5"), new Vector2(62f, 62f));

            var betPanel = UiFactory.CreateImage("BetPanel", controls, LoadSprite("panel"), Color.white, sliced: true);
            AddStatPanel(betPanel.rectTransform, "TOTAL BET", UiFactory.Hex("FFD86B"), out context.BetText);
            context.BetDetailText = UiFactory.CreateText("BetDetail", betPanel.transform, "5 / line", 18f,
                UiFactory.Hex("8A97B8"));
            UiFactory.Center(context.BetDetailText.rectTransform, new Vector2(0f, -46f), new Vector2(260f, 22f));

            context.BetUpButton = UiFactory.CreateButton("BetUpButton", controls, LoadSprite("button_dark"),
                Color.white, "+", 38f, UiFactory.Hex("D8E0F5"), new Vector2(62f, 62f));

            var winPanel = UiFactory.CreateImage("WinPanel", controls, LoadSprite("panel"), Color.white, sliced: true);
            AddStatPanel(winPanel.rectTransform, "WIN", UiFactory.Hex("FFD86B"), out context.WinText);

            context.SpinButton = UiFactory.CreateButton("SpinButton", controls, LoadSprite("button_gold"),
                Color.white, "SPIN", 54f, UiFactory.Hex("3A2404"), new Vector2(320f, 140f));
        }

        private static void AddStatPanel(RectTransform panel, string label, Color valueColor, out TMP_Text value)
        {
            UiFactory.AddLayoutElement(panel, 290f, 140f);
            panel.sizeDelta = new Vector2(290f, 140f);

            var labelText = UiFactory.CreateText("Label", panel, label, 20f,
                UiFactory.Hex("8A97B8"), TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(labelText.rectTransform, new Vector2(0f, 42f), new Vector2(260f, 26f));

            value = UiFactory.CreateText("Value", panel, "0", 40f,
                valueColor, TextAlignmentOptions.Center, FontStyles.Bold);
            UiFactory.Center(value.rectTransform, new Vector2(0f, 2f), new Vector2(260f, 52f));
        }

        private static void BuildSoundButton(Transform parent)
        {
            var button = UiFactory.CreateButton("SoundButton", parent, LoadSprite("button_dark"),
                Color.white, "♪", 30f, UiFactory.Hex("D8E0F5"), new Vector2(64f, 64f));
            UiFactory.Place(button.image.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-36f, -36f), new Vector2(64f, 64f));

            var toggle = button.gameObject.AddComponent<SoundToggle>();
            toggle.Configure(button, button.GetComponentInChildren<TMP_Text>());
        }

        private static void CreateController(BuildContext context, HudView hud)
        {
            var go = new GameObject("GameController");
            var controller = go.AddComponent<GameController>();
            go.AddComponent<AudioService>();
            controller.Configure(context.Reels, hud, context.SpinButton, context.BetUpButton, context.BetDownButton);
        }

        private static string DisplayName(SlotSymbol symbol)
        {
            switch (symbol)
            {
                case SlotSymbol.Cherry: return "Cherry";
                case SlotSymbol.Lemon: return "Lemon";
                case SlotSymbol.Grape: return "Grape";
                case SlotSymbol.Bell: return "Bell";
                case SlotSymbol.Bar: return "Bar";
                case SlotSymbol.Seven: return "Seven";
                case SlotSymbol.Diamond: return "Diamond";
                case SlotSymbol.Wild: return "Wild";
                default: return symbol.ToString();
            }
        }

        private static string SymbolFileName(SlotSymbol symbol)
        {
            switch (symbol)
            {
                case SlotSymbol.Cherry: return "symbol_cherry";
                case SlotSymbol.Lemon: return "symbol_lemon";
                case SlotSymbol.Grape: return "symbol_grape";
                case SlotSymbol.Bell: return "symbol_bell";
                case SlotSymbol.Bar: return "symbol_bar";
                case SlotSymbol.Seven: return "symbol_seven";
                case SlotSymbol.Diamond: return "symbol_diamond";
                case SlotSymbol.Wild: return "symbol_wild";
                case SlotSymbol.Scatter: return "symbol_scatter";
                default: return "symbol_cherry";
            }
        }

        private static Sprite LoadSprite(string name)
        {
            string path = SpriteFactory.ArtFolder + "/" + name + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogError("[SlotGame] Missing sprite at " + path);
            }

            return sprite;
        }
    }
}
