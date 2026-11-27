using System.IO;
using UnityEditor;
using UnityEngine;

namespace SlotGame.Editor
{
    /// <summary>
    /// Generates every sprite used by the game into <c>Assets/Resources/Art</c>.
    /// All art is original and produced procedurally, so the project has no
    /// external asset dependencies.
    /// </summary>
    public static class SpriteFactory
    {
        public const string ArtFolder = "Assets/Resources/Art";

        private const int SymbolSize = 256;
        private const float Center = 128f;

        [MenuItem("SlotGame/Art/Regenerate All Sprites")]
        public static void GenerateAll()
        {
            EnsureFolders();

            GenerateSymbol(SlotSymbolFor(SymbolId.Cherry), DrawCherry);
            GenerateSymbol(SlotSymbolFor(SymbolId.Lemon), DrawLemon);
            GenerateSymbol(SlotSymbolFor(SymbolId.Grape), DrawGrape);
            GenerateSymbol(SlotSymbolFor(SymbolId.Bell), DrawBell);
            GenerateSymbol(SlotSymbolFor(SymbolId.Bar), DrawBar);
            GenerateSymbol(SlotSymbolFor(SymbolId.Seven), DrawSeven);
            GenerateSymbol(SlotSymbolFor(SymbolId.Diamond), DrawDiamond);
            GenerateSymbol(SlotSymbolFor(SymbolId.Wild), DrawWild);
            GenerateSymbol(SlotSymbolFor(SymbolId.Scatter), DrawScatter);

            GenerateBackground();
            GenerateVignette();
            GenerateGlow();
            GeneratePanel();
            GeneratePanelGold();
            GenerateCell();
            GenerateButtonGold();
            GenerateButtonDark();
            GenerateFrameGold();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SlotGame] ART_GENERATED");
        }

        private enum SymbolId
        {
            Cherry,
            Lemon,
            Grape,
            Bell,
            Bar,
            Seven,
            Diamond,
            Wild,
            Scatter,
        }

        private static SlotGame.Core.SlotSymbol SlotSymbolFor(SymbolId id) => (SlotGame.Core.SlotSymbol)(int)id;

        private static string SymbolName(SymbolId id)
        {
            switch (id)
            {
                case SymbolId.Cherry: return "symbol_cherry";
                case SymbolId.Lemon: return "symbol_lemon";
                case SymbolId.Grape: return "symbol_grape";
                case SymbolId.Bell: return "symbol_bell";
                case SymbolId.Bar: return "symbol_bar";
                case SymbolId.Seven: return "symbol_seven";
                case SymbolId.Diamond: return "symbol_diamond";
                case SymbolId.Wild: return "symbol_wild";
                default: return "symbol_scatter";
            }
        }

        private static void GenerateSymbol(SlotGame.Core.SlotSymbol symbol, System.Action<TexturePainter> draw)
        {
            var painter = new TexturePainter(SymbolSize, SymbolSize, 3);
            SymbolBadge(painter, Tint(symbol));
            draw(painter);
            Save(SymbolName((SymbolId)(int)symbol), painter, Vector4.zero);
        }

        private static Color Tint(SlotGame.Core.SlotSymbol symbol)
        {
            switch (symbol)
            {
                case SlotGame.Core.SlotSymbol.Cherry: return Hex("E8394A");
                case SlotGame.Core.SlotSymbol.Lemon: return Hex("F5CE3E");
                case SlotGame.Core.SlotSymbol.Grape: return Hex("9B59D0");
                case SlotGame.Core.SlotSymbol.Bell: return Hex("F0B429");
                case SlotGame.Core.SlotSymbol.Bar: return Hex("4D7BC0");
                case SlotGame.Core.SlotSymbol.Seven: return Hex("E23B3B");
                case SlotGame.Core.SlotSymbol.Diamond: return Hex("41D6E8");
                case SlotGame.Core.SlotSymbol.Wild: return Hex("B44BE8");
                default: return Hex("FFC93C");
            }
        }

        private static void SymbolBadge(TexturePainter p, Color tint)
        {
            p.FillRadial(new Vector2(Center, Center), 128f,
                new Color(tint.r, tint.g, tint.b, 0.42f),
                new Color(tint.r, tint.g, tint.b, 0f));

            p.FillCircle(new Vector2(Center, Center), 104f, new Color(0.03f, 0.05f, 0.09f, 0.9f));
            p.FillCircle(new Vector2(Center, Center), 100f, new Color(tint.r, tint.g, tint.b, 0.16f));
            p.FillCircle(new Vector2(Center, Center), 96f, new Color(0.04f, 0.06f, 0.11f, 0.55f));
        }

        private static void DrawCherry(TexturePainter p)
        {
            var red = Hex("E8394A");
            var redDark = Hex("A81F30");
            var green = Hex("46A85A");

            p.DrawLine(new Vector2(104f, 112f), new Vector2(140f, 186f), 9f, green);
            p.DrawLine(new Vector2(166f, 98f), new Vector2(140f, 186f), 9f, green);
            p.FillEllipse(new Vector2(162f, 192f), 30f, 13f, green);
            p.FillEllipse(new Vector2(174f, 198f), 17f, 7f, Hex("7CD98A"));

            p.FillCircle(new Vector2(96f, 86f), 48f, redDark);
            p.FillCircle(new Vector2(96f, 90f), 46f, red);
            p.FillCircle(new Vector2(166f, 76f), 44f, redDark);
            p.FillCircle(new Vector2(166f, 80f), 42f, red);

            p.FillCircle(new Vector2(80f, 106f), 15f, new Color(1f, 1f, 1f, 0.35f));
            p.FillCircle(new Vector2(152f, 96f), 12f, new Color(1f, 1f, 1f, 0.3f));
        }

        private static void DrawLemon(TexturePainter p)
        {
            var yellow = Hex("F5CE3E");
            var dark = Hex("D9A916");

            p.FillEllipse(new Vector2(Center, 116f), 86f, 63f, dark);
            p.FillEllipse(new Vector2(Center, 120f), 82f, 59f, yellow);
            p.FillPolygon(new[] { new Vector2(42f, 120f), new Vector2(68f, 144f), new Vector2(68f, 96f) }, yellow);
            p.FillPolygon(new[] { new Vector2(214f, 120f), new Vector2(188f, 144f), new Vector2(188f, 96f) }, yellow);

            p.FillEllipse(new Vector2(170f, 182f), 28f, 14f, Hex("46A85A"));
            p.DrawLine(new Vector2(150f, 174f), new Vector2(168f, 158f), 6f, Hex("2E7D42"));
            p.FillEllipse(new Vector2(102f, 140f), 30f, 18f, new Color(1f, 1f, 1f, 0.28f));
        }

        private static void DrawGrape(TexturePainter p)
        {
            var purple = Hex("9B59D0");
            var purpleDark = Hex("6E3AA0");

            p.FillEllipse(new Vector2(150f, 204f), 30f, 14f, Hex("46A85A"));
            p.DrawLine(new Vector2(128f, 200f), new Vector2(128f, 214f), 6f, Hex("2E7D42"));

            var berries = new[]
            {
                new Vector2(104f, 168f), new Vector2(152f, 168f),
                new Vector2(80f, 136f), new Vector2(128f, 136f), new Vector2(176f, 136f),
                new Vector2(104f, 104f), new Vector2(152f, 104f),
                new Vector2(128f, 72f),
            };

            foreach (var berry in berries)
            {
                p.FillCircle(berry, 27f, purpleDark);
                p.FillCircle(berry + new Vector2(-2f, 2f), 25f, purple);
                p.FillCircle(berry + new Vector2(-9f, 10f), 8f, new Color(1f, 1f, 1f, 0.22f));
            }
        }

        private static void DrawBell(TexturePainter p)
        {
            var gold = Hex("F0B429");
            var goldDark = Hex("C58A12");
            var goldLight = Hex("FFE08A");

            p.FillCircle(new Vector2(Center, 188f), 14f, goldDark);
            p.FillCircle(new Vector2(Center, 190f), 11f, gold);

            p.FillPolygon(new[]
            {
                new Vector2(128f, 182f), new Vector2(146f, 158f), new Vector2(156f, 112f),
                new Vector2(176f, 78f), new Vector2(80f, 78f), new Vector2(100f, 112f), new Vector2(110f, 158f),
            }, goldDark);

            p.FillPolygon(new[]
            {
                new Vector2(128f, 174f), new Vector2(141f, 156f), new Vector2(151f, 112f),
                new Vector2(167f, 84f), new Vector2(89f, 84f), new Vector2(105f, 112f), new Vector2(115f, 156f),
            }, gold);

            p.FillRoundedRect(72f, 64f, 112f, 22f, 11f, goldDark);
            p.FillRoundedRect(78f, 68f, 100f, 12f, 6f, goldLight);
            p.FillCircle(new Vector2(128f, 58f), 13f, goldDark);
            p.FillCircle(new Vector2(126f, 60f), 10f, goldLight);

            p.DrawLine(new Vector2(112f, 150f), new Vector2(102f, 100f), 7f, new Color(1f, 1f, 1f, 0.35f));
        }

        private static void DrawBar(TexturePainter p)
        {
            var gold = Hex("F0B429");
            var navy = Hex("16233F");

            p.FillRoundedRect(52f, 92f, 152f, 76f, 16f, gold);
            p.FillRoundedRect(58f, 98f, 140f, 64f, 12f, navy);

            p.FillRoundedRect(70f, 132f, 116f, 12f, 6f, gold);
            p.FillRoundedRect(70f, 114f, 116f, 12f, 6f, gold);
            p.FillRoundedRect(70f, 96f, 116f, 12f, 6f, gold);

            p.FillCircle(new Vector2(64f, 132f), 4f, new Color(1f, 1f, 1f, 0.5f));
            p.FillCircle(new Vector2(192f, 132f), 4f, new Color(1f, 1f, 1f, 0.5f));
        }

        private static void DrawSeven(TexturePainter p)
        {
            var red = Hex("E23B3B");
            var redDark = Hex("A81F28");

            p.FillPolygon(new[]
            {
                new Vector2(64f, 152f), new Vector2(192f, 152f),
                new Vector2(192f, 188f), new Vector2(64f, 188f),
            }, red);

            p.FillPolygon(new[]
            {
                new Vector2(192f, 152f), new Vector2(158f, 152f),
                new Vector2(100f, 54f), new Vector2(134f, 54f),
            }, red);

            p.DrawLine(new Vector2(66f, 154f), new Vector2(190f, 154f), 4f, redDark);
            p.DrawLine(new Vector2(78f, 180f), new Vector2(178f, 180f), 6f, new Color(1f, 1f, 1f, 0.22f));
        }

        private static void DrawDiamond(TexturePainter p)
        {
            var cyan = Hex("41D6E8");
            var cyanDark = Hex("1E9BB5");
            var light = new Color(1f, 1f, 1f, 0.3f);

            p.FillPolygon(new[]
            {
                new Vector2(128f, 206f), new Vector2(200f, 124f),
                new Vector2(128f, 42f), new Vector2(56f, 124f),
            }, cyanDark);

            p.FillPolygon(new[]
            {
                new Vector2(128f, 198f), new Vector2(192f, 124f),
                new Vector2(128f, 50f), new Vector2(64f, 124f),
            }, cyan);

            p.FillPolygon(new[]
            {
                new Vector2(128f, 198f), new Vector2(64f, 124f), new Vector2(128f, 124f),
            }, light);

            p.FillPolygon(Star(new Vector2(106f, 148f), 18f, 6f, 4), new Color(1f, 1f, 1f, 0.85f));
        }

        private static void DrawWild(TexturePainter p)
        {
            var purple = Hex("B44BE8");
            var purpleDark = Hex("7A2AA8");
            var gold = Hex("FFD24A");

            p.FillPolygon(Star(new Vector2(Center, Center), 106f, 44f, 8), purpleDark);
            p.FillPolygon(Star(new Vector2(Center, Center), 98f, 40f, 8), purple);

            p.FillCircle(new Vector2(Center, Center), 54f, gold);
            p.FillCircle(new Vector2(Center, Center), 46f, Hex("2A1140"));

            var w = new[]
            {
                new Vector2(98f, 112f), new Vector2(112f, 74f), new Vector2(123f, 96f),
                new Vector2(134f, 74f), new Vector2(148f, 112f),
            };
            for (int i = 0; i < w.Length - 1; i++) p.DrawLine(w[i], w[i + 1], 11f, gold);
        }

        private static void DrawScatter(TexturePainter p)
        {
            var gold = Hex("FFC93C");
            var goldDark = Hex("D99A0F");
            var light = Hex("FFF0B0");

            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 0.25f;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                p.DrawLine(new Vector2(Center, Center) + direction * 104f,
                    new Vector2(Center, Center) + direction * 118f, 5f, new Color(1f, 0.85f, 0.35f, 0.7f));
            }

            p.FillPolygon(Star(new Vector2(Center, Center), 96f, 40f, 5), goldDark);
            p.FillPolygon(Star(new Vector2(Center, Center), 88f, 36f, 5), gold);
            p.FillCircle(new Vector2(Center, Center), 32f, goldDark);
            p.FillPolygon(Star(new Vector2(Center, Center), 24f, 9f, 5), light);
        }

        private static void GenerateBackground()
        {
            var p = new TexturePainter(512, 512, 2);
            p.FillVerticalGradient(Hex("05070E"), Hex("1B2140"));

            p.FillRadial(new Vector2(256f, 440f), 320f,
                new Color(0.36f, 0.23f, 0.62f, 0.55f), new Color(0.36f, 0.23f, 0.62f, 0f));
            p.FillRadial(new Vector2(50f, 80f), 260f,
                new Color(0.05f, 0.35f, 0.45f, 0.32f), new Color(0.05f, 0.35f, 0.45f, 0f));
            p.FillRadial(new Vector2(470f, 190f), 220f,
                new Color(0.62f, 0.44f, 0.14f, 0.26f), new Color(0.62f, 0.44f, 0.14f, 0f));

            Save("bg", p, Vector4.zero);
        }

        private static void GenerateVignette()
        {
            var p = new TexturePainter(512, 512, 2);
            p.FillRadial(new Vector2(256f, 256f), 340f,
                new Color(0f, 0f, 0f, 0f), new Color(0f, 0f, 0f, 0.8f));
            Save("vignette", p, Vector4.zero);
        }

        private static void GenerateGlow()
        {
            var p = new TexturePainter(256, 256, 2);
            p.FillRadial(new Vector2(128f, 128f), 126f,
                new Color(1f, 0.86f, 0.5f, 0.55f), new Color(1f, 0.86f, 0.5f, 0f));
            Save("glow", p, Vector4.zero);
        }

        private static void GeneratePanel()
        {
            var p = new TexturePainter(256, 256, 2);
            p.FillRoundedRect(0f, 0f, 256f, 256f, 40f, Hex("2A3A5C"));
            p.FillRoundedRect(2f, 2f, 252f, 252f, 38f, Hex("0E1526"));
            p.FillRoundedRect(8f, 8f, 240f, 240f, 34f, new Color(1f, 1f, 1f, 0.015f));
            p.FillRoundedRect(20f, 238f, 216f, 6f, 3f, new Color(1f, 1f, 1f, 0.05f));
            Save("panel", p, new Vector4(48f, 48f, 48f, 48f));
        }

        private static void GeneratePanelGold()
        {
            var p = new TexturePainter(256, 256, 2);
            p.FillRoundedRectGradient(0f, 0f, 256f, 256f, 44f, Hex("A9761F"), Hex("F6D97A"));
            p.FillRoundedRect(6f, 6f, 244f, 244f, 40f, Hex("0B1220"));
            p.FillRoundedRect(10f, 10f, 236f, 236f, 37f, Hex("111B30"));
            p.FillRoundedRect(20f, 232f, 216f, 6f, 3f, new Color(1f, 1f, 1f, 0.05f));
            Save("panel_gold", p, new Vector4(50f, 50f, 50f, 50f));
        }

        private static void GenerateCell()
        {
            var p = new TexturePainter(128, 128, 2);
            p.FillRoundedRect(0f, 0f, 128f, 128f, 26f, Hex("2C3B5E"));
            p.FillRoundedRect(2f, 2f, 124f, 124f, 25f, Hex("070C16"));
            p.FillRoundedRectGradient(4f, 4f, 120f, 120f, 23f, Hex("0A1120"), Hex("121C33"));
            p.FillRoundedRect(14f, 112f, 100f, 6f, 3f, new Color(1f, 1f, 1f, 0.05f));
            Save("cell", p, new Vector4(30f, 30f, 30f, 30f));
        }

        private static void GenerateButtonGold()
        {
            var p = new TexturePainter(256, 128, 2);
            p.FillRoundedRectGradient(0f, 0f, 256f, 128f, 32f, Hex("D89B22"), Hex("FFE08A"));
            p.FillRoundedRectGradient(6f, 62f, 244f, 56f, 26f, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.28f));
            p.FillRoundedRect(10f, 8f, 236f, 8f, 4f, new Color(0.45f, 0.28f, 0.05f, 0.25f));
            Save("button_gold", p, new Vector4(40f, 40f, 40f, 40f));
        }

        private static void GenerateButtonDark()
        {
            var p = new TexturePainter(256, 128, 2);
            p.FillRoundedRect(0f, 0f, 256f, 128f, 32f, Hex("3E5078"));
            p.FillRoundedRect(2f, 2f, 252f, 124f, 31f, Hex("1B2438"));
            p.FillRoundedRectGradient(4f, 4f, 248f, 120f, 29f, Hex("1B2438"), Hex("2A3757"));
            p.FillRoundedRectGradient(6f, 62f, 244f, 56f, 26f, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.08f));
            Save("button_dark", p, new Vector4(40f, 40f, 40f, 40f));
        }

        private static void GenerateFrameGold()
        {
            var p = new TexturePainter(128, 128, 2);
            p.FillRoundedRect(0f, 0f, 128f, 128f, 14f, Hex("D9A63C"));
            p.ClearRoundedRect(5f, 5f, 118f, 118f, 11f);
            Save("frame_gold", p, new Vector4(16f, 16f, 16f, 16f));
        }

        private static Vector2[] Star(Vector2 center, float outerRadius, float innerRadius, int points)
        {
            int count = points * 2;
            var vertices = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                float radius = (i % 2 == 0) ? outerRadius : innerRadius;
                float angle = Mathf.PI * 0.5f + i * Mathf.PI / points;
                vertices[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }

            return vertices;
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }

            if (!AssetDatabase.IsValidFolder(ArtFolder))
            {
                AssetDatabase.CreateFolder("Assets/Resources", "Art");
            }
        }

        private static Sprite Save(string name, TexturePainter painter, Vector4 border)
        {
            string assetPath = ArtFolder + "/" + name + ".png";
            string fullPath = Path.Combine(Application.dataPath, "Resources/Art", name + ".png");

            var texture = painter.ToTexture();
            File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = border;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString("#" + hex.TrimStart('#'), out var color)
                ? color
                : Color.magenta;
        }
    }
}
