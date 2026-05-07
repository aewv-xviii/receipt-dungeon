using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ReceiptDungeon.Editor
{
    public static class ReceiptDungeonArtGenerator
    {
        public const string GeneratedArtPath = "Assets/_ReceiptDungeon/Art/Generated";
        public const string AiArtPath = "Assets/_ReceiptDungeon/Art/AI";

        [MenuItem("Tools/Receipt Dungeon/Generate Procedural Art")]
        public static void GenerateProceduralArt()
        {
            EnsureFolder("Assets/_ReceiptDungeon");
            EnsureFolder("Assets/_ReceiptDungeon/Art");
            EnsureFolder(GeneratedArtPath);

            CreateSprite("hero_wallet", tex => DrawHero(tex));
            CreateSprite("enemy_coffee", tex => DrawMonster(tex, new Color32(168, 104, 64, 255), "cup"));
            CreateSprite("enemy_bag", tex => DrawMonster(tex, new Color32(241, 241, 250, 255), "bag"));
            CreateSprite("enemy_delivery", tex => DrawMonster(tex, new Color32(209, 143, 86, 255), "box"));
            CreateSprite("enemy_taxi", tex => DrawMonster(tex, new Color32(48, 69, 82, 255), "taxi"));
            CreateSprite("enemy_subscription", tex => DrawMonster(tex, new Color32(190, 151, 255, 255), "ghost"));
            CreateSprite("enemy_cart", tex => DrawMonster(tex, new Color32(82, 111, 132, 255), "cart"));
            CreateSprite("boss_bill", DrawBoss);
            CreateSprite("icon_point_beam", tex => DrawIcon(tex, "beam", new Color32(60, 210, 255, 255)));
            CreateSprite("icon_receipt_sweep", tex => DrawIcon(tex, "receipt", new Color32(255, 255, 255, 255)));
            CreateSprite("icon_coupon_slash", tex => DrawIcon(tex, "coupon", new Color32(255, 104, 126, 255)));
            CreateSprite("icon_point_bomb", tex => DrawIcon(tex, "bomb", new Color32(255, 204, 52, 255)));
            CreateSprite("icon_auto_pay", tex => DrawIcon(tex, "auto", new Color32(76, 221, 155, 255)));
            CreateSprite("icon_one_plus_one", tex => DrawIcon(tex, "plus", new Color32(255, 235, 95, 255)));
            CreateSprite("ui_panel", tex => DrawPanel(tex, new Color32(255, 255, 255, 250), new Color32(68, 93, 124, 255)));
            CreateSprite("ui_card", tex => DrawPanel(tex, new Color32(255, 254, 248, 255), new Color32(80, 111, 148, 255)));
            CreateSprite("ui_button", tex => DrawPanel(tex, new Color32(255, 222, 70, 255), new Color32(126, 93, 20, 255)));
            CreateSprite("ui_dark_pill", tex => DrawPanel(tex, new Color32(21, 33, 52, 245), new Color32(80, 111, 148, 255)));
            CreateSprite("ui_gold_card", tex => DrawPanel(tex, new Color32(255, 232, 108, 255), new Color32(146, 102, 28, 255)));
            CreateSprite("ui_green_card", tex => DrawPanel(tex, new Color32(158, 245, 154, 255), new Color32(46, 139, 91, 255)));
            CreateSprite("ui_purple_card", tex => DrawPanel(tex, new Color32(218, 122, 255, 255), new Color32(110, 54, 156, 255)));
            CreateSprite("bg_receipts", DrawBackground);
            CreateSprite("vfx_circle", tex => DrawCircle(tex, 128, 128, 112, new Color32(255, 255, 255, 255)));
            CreateSprite("vfx_square", tex => DrawRect(tex, 0, 0, 256, 256, new Color32(255, 255, 255, 255)));
            CreateSprite("vfx_star", DrawStar);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        public static Sprite LoadSprite(string spriteName)
        {
            var aiSingle = AssetDatabase.LoadAssetAtPath<Sprite>($"{AiArtPath}/{spriteName}.png");
            if (aiSingle != null)
            {
                return aiSingle;
            }

            var aiCharacters = LoadSpriteFromSheet($"{AiArtPath}/ai_characters.png", spriteName);
            if (aiCharacters != null)
            {
                return aiCharacters;
            }

            var aiCards = LoadSpriteFromSheet($"{AiArtPath}/ai_cards.png", spriteName);
            if (aiCards != null)
            {
                return aiCards;
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>($"{GeneratedArtPath}/{spriteName}.png");
        }

        private static Sprite LoadSpriteFromSheet(string path, string spriteName)
        {
            var sprites = AssetDatabase.LoadAllAssetRepresentationsAtPath(path);
            for (var i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] is Sprite sprite && sprite.name == spriteName)
                {
                    return sprite;
                }
            }

            return null;
        }

        public static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }

        private static void CreateSprite(string name, Action<Texture2D> draw)
        {
            var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false);
            Clear(tex);
            draw(tex);
            tex.Apply();

            var relativePath = $"{GeneratedArtPath}/{name}.png";
            var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), relativePath);
            File.WriteAllBytes(absolutePath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(relativePath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(relativePath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 100f;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static void Clear(Texture2D tex)
        {
            var clear = new Color32(0, 0, 0, 0);
            for (var y = 0; y < tex.height; y++)
            {
                for (var x = 0; x < tex.width; x++)
                {
                    tex.SetPixel(x, y, clear);
                }
            }
        }

        private static void DrawHero(Texture2D tex)
        {
            var ink = new Color32(43, 36, 42, 255);
            var hair = new Color32(96, 58, 42, 255);
            var skin = new Color32(255, 207, 170, 255);
            var hoodie = new Color32(255, 204, 49, 255);

            DrawCircle(tex, 128, 34, 86, new Color32(12, 18, 32, 72));

            DrawRoundedRect(tex, 54, 36, 70, 34, 16, Color.white);
            DrawRoundedRect(tex, 136, 36, 62, 34, 16, Color.white);
            DrawRoundedRect(tex, 63, 42, 52, 20, 10, new Color32(255, 244, 224, 255));
            DrawRoundedRect(tex, 145, 42, 44, 20, 10, new Color32(255, 244, 224, 255));

            DrawRoundedRect(tex, 67, 58, 118, 92, 28, Color.white);
            DrawRoundedRect(tex, 76, 66, 100, 78, 24, hoodie);
            DrawRoundedRect(tex, 94, 66, 50, 42, 14, new Color32(255, 238, 116, 255));
            DrawRoundedRect(tex, 70, 54, 112, 18, 9, new Color32(45, 72, 110, 255));
            DrawLine(tex, 86, 116, 51, 97, Color.white, 22);
            DrawLine(tex, 86, 116, 54, 99, hoodie, 13);
            DrawLine(tex, 166, 115, 218, 141, Color.white, 22);
            DrawLine(tex, 166, 115, 212, 139, hoodie, 13);

            DrawRoundedRect(tex, 199, 125, 38, 45, 7, Color.white);
            DrawRoundedRect(tex, 205, 130, 27, 35, 5, new Color32(255, 225, 69, 255));
            DrawCircle(tex, 218, 148, 9, new Color32(255, 248, 190, 255));
            DrawRect(tex, 215, 141, 6, 15, new Color32(218, 155, 24, 255));

            DrawCircle(tex, 80, 176, 35, Color.white);
            DrawCircle(tex, 80, 176, 26, hair);
            DrawCircle(tex, 128, 158, 62, Color.white);
            DrawCircle(tex, 128, 158, 54, skin);
            DrawCircle(tex, 111, 190, 42, hair);
            DrawCircle(tex, 72, 198, 23, hair);
            DrawCircle(tex, 145, 194, 34, hair);
            DrawRect(tex, 82, 166, 96, 32, hair);
            DrawCircle(tex, 105, 156, 8, ink);
            DrawCircle(tex, 151, 156, 8, ink);
            DrawCircle(tex, 108, 159, 3, Color.white);
            DrawCircle(tex, 154, 159, 3, Color.white);
            DrawCircle(tex, 93, 138, 9, new Color32(255, 134, 126, 120));
            DrawCircle(tex, 164, 138, 9, new Color32(255, 134, 126, 120));
            DrawRoundedRect(tex, 114, 131, 30, 11, 5, new Color32(255, 94, 106, 255));
            DrawRoundedRect(tex, 121, 136, 16, 4, 2, new Color32(255, 216, 220, 255));

            DrawRoundedRect(tex, 44, 88, 30, 54, 9, Color.white);
            DrawRoundedRect(tex, 49, 93, 20, 43, 7, new Color32(74, 146, 86, 255));
            DrawCircle(tex, 59, 124, 6, new Color32(255, 218, 77, 255));
            DrawLine(tex, 58, 91, 94, 140, new Color32(45, 72, 110, 255), 7);
        }

        private static void DrawMonster(Texture2D tex, Color32 color, string icon)
        {
            DrawCircle(tex, 128, 118, 78, new Color32(44, 63, 88, 42));
            switch (icon)
            {
                case "cup":
                    DrawRoundedRect(tex, 75, 54, 106, 132, 24, Color.white);
                    DrawRoundedRect(tex, 84, 62, 88, 112, 20, new Color32(218, 148, 88, 255));
                    DrawRoundedRect(tex, 74, 176, 108, 20, 10, new Color32(255, 238, 206, 255));
                    DrawRoundedRect(tex, 92, 190, 72, 14, 7, new Color32(117, 72, 47, 255));
                    DrawFace(tex, 103, 121, 151, 121, 110, 91, false);
                    break;
                case "bag":
                    DrawRoundedRect(tex, 62, 58, 132, 128, 26, Color.white);
                    DrawRoundedRect(tex, 72, 66, 112, 108, 22, color);
                    DrawLine(tex, 102, 176, 102, 204, new Color32(68, 86, 106, 255), 7);
                    DrawLine(tex, 154, 176, 154, 204, new Color32(68, 86, 106, 255), 7);
                    DrawLine(tex, 102, 204, 154, 204, new Color32(68, 86, 106, 255), 7);
                    DrawRoundedRect(tex, 88, 146, 80, 14, 7, new Color32(255, 247, 177, 255));
                    DrawFace(tex, 101, 116, 155, 116, 108, 88, true);
                    break;
                case "box":
                    DrawRoundedRect(tex, 56, 62, 144, 124, 18, Color.white);
                    DrawRoundedRect(tex, 66, 70, 124, 106, 14, color);
                    DrawRect(tex, 66, 128, 124, 12, new Color32(255, 218, 165, 255));
                    DrawLine(tex, 128, 72, 128, 176, new Color32(208, 92, 61, 255), 7);
                    DrawFace(tex, 98, 116, 158, 116, 107, 88, false);
                    break;
                case "taxi":
                    DrawRoundedRect(tex, 50, 76, 156, 96, 26, Color.white);
                    DrawRoundedRect(tex, 60, 86, 136, 76, 22, color);
                    DrawRoundedRect(tex, 88, 154, 80, 26, 10, new Color32(255, 239, 84, 255));
                    DrawRect(tex, 95, 164, 15, 8, new Color32(61, 75, 92, 255));
                    DrawRect(tex, 118, 164, 15, 8, Color.white);
                    DrawRect(tex, 141, 164, 15, 8, new Color32(61, 75, 92, 255));
                    DrawCircle(tex, 82, 84, 12, new Color32(61, 75, 92, 255));
                    DrawCircle(tex, 174, 84, 12, new Color32(61, 75, 92, 255));
                    DrawFace(tex, 101, 122, 155, 122, 110, 98, true);
                    break;
                case "ghost":
                    DrawCircle(tex, 128, 142, 72, Color.white);
                    DrawCircle(tex, 128, 142, 62, color);
                    DrawRect(tex, 68, 76, 120, 66, color);
                    DrawCircle(tex, 88, 76, 20, color);
                    DrawCircle(tex, 128, 76, 20, color);
                    DrawCircle(tex, 168, 76, 20, color);
                    DrawFace(tex, 101, 148, 155, 148, 106, 118, false);
                    break;
                case "cart":
                    DrawRoundedRect(tex, 60, 84, 136, 84, 20, Color.white);
                    DrawRoundedRect(tex, 72, 94, 112, 62, 16, color);
                    DrawLine(tex, 72, 160, 190, 176, new Color32(61, 75, 92, 255), 8);
                    DrawLine(tex, 66, 100, 72, 160, new Color32(61, 75, 92, 255), 7);
                    DrawCircle(tex, 92, 82, 12, new Color32(61, 75, 92, 255));
                    DrawCircle(tex, 166, 82, 12, new Color32(61, 75, 92, 255));
                    DrawFace(tex, 102, 125, 156, 125, 108, 101, true);
                    break;
            }
            DrawCircle(tex, 72, 90, 13, new Color32(255, 255, 255, 110));
            DrawCircle(tex, 190, 156, 10, new Color32(255, 255, 255, 120));
        }

        private static void DrawBoss(Texture2D tex)
        {
            DrawRoundedRect(tex, 38, 22, 180, 210, 24, new Color32(44, 63, 88, 48));
            DrawRoundedRect(tex, 35, 28, 180, 206, 24, Color.white);
            DrawRoundedRect(tex, 48, 40, 154, 180, 18, new Color32(255, 247, 226, 255));
            DrawRect(tex, 60, 196, 132, 10, new Color32(247, 106, 99, 255));
            DrawRect(tex, 70, 166, 116, 7, new Color32(101, 126, 148, 255));
            DrawRect(tex, 70, 142, 110, 7, new Color32(101, 126, 148, 255));
            DrawRect(tex, 70, 118, 90, 7, new Color32(101, 126, 148, 255));
            DrawFace(tex, 96, 88, 160, 88, 102, 58, false);
            DrawCircle(tex, 200, 194, 28, new Color32(255, 96, 82, 255));
            DrawCircle(tex, 200, 194, 22, Color.white);
            DrawRect(tex, 195, 184, 10, 28, new Color32(255, 96, 82, 255));
            DrawCircle(tex, 200, 176, 5, new Color32(255, 96, 82, 255));
        }

        private static void DrawIcon(Texture2D tex, string type, Color32 color)
        {
            DrawCircle(tex, 128, 128, 96, new Color32(255, 255, 255, 245));
            DrawCircle(tex, 128, 128, 82, new Color32(238, 247, 255, 255));
            switch (type)
            {
                case "beam":
                    DrawLine(tex, 72, 78, 184, 178, color, 18);
                    DrawCircle(tex, 184, 178, 18, color);
                    break;
                case "receipt":
                    DrawRoundedRect(tex, 86, 56, 84, 146, 8, color);
                    DrawRect(tex, 104, 162, 48, 7, new Color32(88, 114, 139, 255));
                    DrawRect(tex, 104, 132, 58, 7, new Color32(88, 114, 139, 255));
                    DrawRect(tex, 104, 102, 42, 7, new Color32(88, 114, 139, 255));
                    break;
                case "coupon":
                    DrawRoundedRect(tex, 62, 92, 132, 72, 14, color);
                    DrawCircle(tex, 62, 128, 14, new Color32(238, 247, 255, 255));
                    DrawCircle(tex, 194, 128, 14, new Color32(238, 247, 255, 255));
                    DrawLine(tex, 94, 98, 162, 158, Color.white, 10);
                    break;
                case "bomb":
                    DrawCircle(tex, 120, 118, 48, color);
                    DrawLine(tex, 151, 152, 177, 178, new Color32(68, 80, 95, 255), 8);
                    DrawCircle(tex, 184, 185, 13, new Color32(255, 96, 73, 255));
                    break;
                case "auto":
                    DrawCircle(tex, 128, 128, 58, color);
                    DrawCircle(tex, 128, 128, 38, new Color32(238, 247, 255, 255));
                    DrawLine(tex, 142, 184, 178, 160, color, 12);
                    DrawLine(tex, 76, 96, 104, 70, color, 12);
                    break;
                case "plus":
                    DrawRoundedRect(tex, 64, 94, 58, 74, 10, color);
                    DrawRoundedRect(tex, 134, 94, 58, 74, 10, new Color32(255, 172, 72, 255));
                    DrawRect(tex, 94, 118, 8, 26, new Color32(62, 83, 105, 255));
                    DrawRect(tex, 85, 127, 26, 8, new Color32(62, 83, 105, 255));
                    DrawRect(tex, 152, 127, 24, 8, new Color32(62, 83, 105, 255));
                    break;
            }
        }

        private static void DrawPanel(Texture2D tex, Color32 fill, Color32 border)
        {
            DrawRoundedRect(tex, 14, 4, 230, 232, 28, new Color32(31, 46, 70, 52));
            DrawRoundedRect(tex, 8, 14, 240, 230, 28, border);
            DrawRoundedRect(tex, 17, 24, 222, 208, 24, fill);
            DrawRoundedRect(tex, 34, 204, 188, 16, 8, new Color32(255, 255, 255, 76));
        }

        private static void DrawBackground(Texture2D tex)
        {
            for (var y = 0; y < 256; y++)
            {
                var t = y / 255f;
                var c = Color.Lerp(new Color32(35, 53, 86, 255), new Color32(13, 27, 51, 255), t);
                for (var x = 0; x < 256; x++)
                {
                    tex.SetPixel(x, y, c);
                }
            }

            DrawCircle(tex, 178, 214, 24, new Color32(255, 229, 126, 55));
            DrawCircle(tex, 179, 215, 12, new Color32(255, 249, 192, 70));

            DrawRect(tex, 0, 78, 48, 118, new Color32(30, 55, 82, 255));
            DrawRect(tex, 15, 112, 44, 108, new Color32(43, 67, 98, 255));
            DrawRect(tex, 58, 100, 34, 92, new Color32(27, 48, 76, 255));
            DrawRect(tex, 204, 82, 52, 130, new Color32(34, 49, 80, 255));
            DrawRect(tex, 174, 112, 46, 92, new Color32(45, 63, 98, 255));
            DrawRect(tex, 143, 96, 34, 72, new Color32(25, 43, 73, 255));

            for (var i = 0; i < 42; i++)
            {
                var x = 8 + i * 19 % 238;
                var y = 96 + i * 31 % 104;
                var lit = i % 3 != 0;
                DrawRoundedRect(tex, x, y, 7, 10, 2, lit ? new Color32(255, 220, 126, 125) : new Color32(68, 91, 123, 100));
            }

            DrawRoundedRect(tex, 22, 120, 18, 42, 6, new Color32(255, 113, 154, 170));
            DrawRoundedRect(tex, 214, 126, 28, 42, 6, new Color32(255, 182, 73, 185));
            DrawRoundedRect(tex, 188, 132, 20, 28, 5, new Color32(78, 222, 246, 160));

            DrawPolygon(tex, new[] { new Vector2(0, 0), new Vector2(256, 0), new Vector2(174, 106), new Vector2(82, 106) }, new Color32(72, 70, 80, 255));
            DrawPolygon(tex, new[] { new Vector2(35, 0), new Vector2(112, 0), new Vector2(119, 106), new Vector2(96, 106) }, new Color32(88, 87, 96, 255));
            DrawPolygon(tex, new[] { new Vector2(145, 0), new Vector2(224, 0), new Vector2(160, 106), new Vector2(137, 106) }, new Color32(62, 62, 73, 255));
            DrawLine(tex, 128, 0, 128, 106, new Color32(255, 225, 120, 75), 4);
            DrawLine(tex, 80, 0, 110, 106, new Color32(255, 255, 255, 50), 2);
            DrawLine(tex, 176, 0, 146, 106, new Color32(255, 255, 255, 42), 2);

            for (var i = 0; i < 12; i++)
            {
                var x = 12 + i * 22;
                var y = 11 + i * 37 % 74;
                DrawRoundedRect(tex, x, y, 26, 17, 4, new Color32(245, 232, 214, 90));
                DrawRect(tex, x + 5, y + 9, 15, 2, new Color32(120, 95, 89, 70));
                DrawRect(tex, x + 5, y + 5, 12, 2, new Color32(120, 95, 89, 55));
            }

            DrawCircle(tex, 42, 63, 5, new Color32(255, 218, 69, 135));
            DrawCircle(tex, 204, 54, 6, new Color32(255, 218, 69, 125));
            DrawCircle(tex, 118, 72, 4, new Color32(255, 255, 255, 110));
        }

        private static void DrawFace(Texture2D tex, int leftEyeX, int eyeY, int rightEyeX, int rightEyeY, int mouthX, int mouthY, bool smile)
        {
            var ink = new Color32(39, 57, 80, 255);
            DrawCircle(tex, leftEyeX, eyeY, 11, ink);
            DrawCircle(tex, rightEyeX, rightEyeY, 11, ink);
            DrawCircle(tex, leftEyeX + 4, eyeY + 4, 4, Color.white);
            DrawCircle(tex, rightEyeX + 4, rightEyeY + 4, 4, Color.white);
            DrawCircle(tex, leftEyeX - 19, eyeY - 17, 8, new Color32(255, 139, 138, 128));
            DrawCircle(tex, rightEyeX + 19, rightEyeY - 17, 8, new Color32(255, 139, 138, 128));
            if (smile)
            {
                DrawRoundedRect(tex, mouthX, mouthY, 40, 14, 7, new Color32(255, 111, 119, 255));
                DrawRoundedRect(tex, mouthX + 8, mouthY + 7, 24, 5, 3, new Color32(255, 210, 210, 255));
            }
            else
            {
                DrawRoundedRect(tex, mouthX, mouthY, 42, 13, 6, new Color32(255, 255, 255, 238));
                DrawRect(tex, mouthX + 7, mouthY + 6, 28, 3, ink);
            }
        }

        private static void DrawStar(Texture2D tex)
        {
            var center = new Vector2(128, 128);
            for (var y = 0; y < 256; y++)
            {
                for (var x = 0; x < 256; x++)
                {
                    var p = new Vector2(x, y) - center;
                    var d = Mathf.Abs(p.x) + Mathf.Abs(p.y);
                    var diag = Mathf.Abs(Mathf.Abs(p.x) - Mathf.Abs(p.y));
                    if (d < 88 || diag < 10 && p.magnitude < 104)
                    {
                        tex.SetPixel(x, y, new Color32(255, 239, 92, 255));
                    }
                }
            }
        }

        private static void DrawRoundedRect(Texture2D tex, int x, int y, int w, int h, int r, Color color)
        {
            for (var py = y; py < y + h; py++)
            {
                for (var px = x; px < x + w; px++)
                {
                    var cx = Mathf.Clamp(px, x + r, x + w - r);
                    var cy = Mathf.Clamp(py, y + r, y + h - r);
                    if ((new Vector2(px - cx, py - cy)).sqrMagnitude <= r * r)
                    {
                        SafeSet(tex, px, py, color);
                    }
                }
            }
        }

        private static void DrawRect(Texture2D tex, int x, int y, int w, int h, Color color)
        {
            for (var py = y; py < y + h; py++)
            {
                for (var px = x; px < x + w; px++)
                {
                    SafeSet(tex, px, py, color);
                }
            }
        }

        private static void DrawCircle(Texture2D tex, int cx, int cy, int radius, Color color)
        {
            var radiusSqr = radius * radius;
            for (var y = cy - radius; y <= cy + radius; y++)
            {
                for (var x = cx - radius; x <= cx + radius; x++)
                {
                    var dx = x - cx;
                    var dy = y - cy;
                    if (dx * dx + dy * dy <= radiusSqr)
                    {
                        SafeSet(tex, x, y, color);
                    }
                }
            }
        }

        private static void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, Color color, int thickness)
        {
            var steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            for (var i = 0; i <= steps; i++)
            {
                var t = steps == 0 ? 0f : i / (float)steps;
                var x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                var y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                DrawCircle(tex, x, y, thickness / 2, color);
            }
        }

        private static void DrawPolygon(Texture2D tex, Vector2[] points, Color color)
        {
            if (points == null || points.Length < 3)
            {
                return;
            }

            var minX = tex.width - 1;
            var maxX = 0;
            var minY = tex.height - 1;
            var maxY = 0;
            for (var i = 0; i < points.Length; i++)
            {
                minX = Mathf.Min(minX, Mathf.FloorToInt(points[i].x));
                maxX = Mathf.Max(maxX, Mathf.CeilToInt(points[i].x));
                minY = Mathf.Min(minY, Mathf.FloorToInt(points[i].y));
                maxY = Mathf.Max(maxY, Mathf.CeilToInt(points[i].y));
            }

            minX = Mathf.Clamp(minX, 0, tex.width - 1);
            maxX = Mathf.Clamp(maxX, 0, tex.width - 1);
            minY = Mathf.Clamp(minY, 0, tex.height - 1);
            maxY = Mathf.Clamp(maxY, 0, tex.height - 1);

            for (var y = minY; y <= maxY; y++)
            {
                for (var x = minX; x <= maxX; x++)
                {
                    if (PointInPolygon(new Vector2(x + 0.5f, y + 0.5f), points))
                    {
                        SafeSet(tex, x, y, color);
                    }
                }
            }
        }

        private static bool PointInPolygon(Vector2 point, Vector2[] polygon)
        {
            var inside = false;
            for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
            {
                var pi = polygon[i];
                var pj = polygon[j];
                if ((pi.y > point.y) != (pj.y > point.y) &&
                    point.x < (pj.x - pi.x) * (point.y - pi.y) / (pj.y - pi.y) + pi.x)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static void SafeSet(Texture2D tex, int x, int y, Color color)
        {
            if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
            {
                tex.SetPixel(x, y, color);
            }
        }
    }
}
