using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ReceiptDungeon.Editor
{
    public static class ReceiptDungeonAIAssetImporter
    {
        private const int CharacterColumns = 4;
        private const int CharacterRows = 2;
        private const int CardColumns = 3;
        private const int CardRows = 2;

        private static readonly string[] CharacterNames =
        {
            "hero_wallet",
            "enemy_coffee",
            "enemy_bag",
            "enemy_delivery",
            "enemy_taxi",
            "enemy_subscription",
            "enemy_cart",
            "boss_bill"
        };

        private static readonly string[] CardNames =
        {
            "icon_point_beam",
            "icon_receipt_sweep",
            "icon_coupon_slash",
            "icon_point_bomb",
            "icon_auto_pay",
            "icon_one_plus_one"
        };

        [MenuItem("Tools/Receipt Dungeon/Import AI Art Sheets")]
        public static void ImportAll()
        {
            ReceiptDungeonArtGenerator.EnsureFolder("Assets/_ReceiptDungeon");
            ReceiptDungeonArtGenerator.EnsureFolder("Assets/_ReceiptDungeon/Art");
            ReceiptDungeonArtGenerator.EnsureFolder(ReceiptDungeonArtGenerator.AiArtPath);

            ImportSingleSprite($"{ReceiptDungeonArtGenerator.AiArtPath}/bg_receipts.png", 100f);
            ImportGridSheet($"{ReceiptDungeonArtGenerator.AiArtPath}/ai_characters.png", CharacterColumns, CharacterRows, CharacterNames, 165f);
            ImportGridSheet($"{ReceiptDungeonArtGenerator.AiArtPath}/ai_cards.png", CardColumns, CardRows, CardNames, 160f);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void ImportSingleSprite(string path, float pixelsPerUnit)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        private static void ImportGridSheet(string path, int columns, int rows, IReadOnlyList<string> names, float pixelsPerUnit)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.maxTextureSize = 2048;

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture == null)
            {
                importer.SaveAndReimport();
                return;
            }

            var cellWidth = texture.width / columns;
            var cellHeight = texture.height / rows;
            var metadata = new SpriteMetaData[Mathf.Min(names.Count, columns * rows)];
            for (var i = 0; i < metadata.Length; i++)
            {
                var column = i % columns;
                var rowFromTop = i / columns;
                var y = texture.height - (rowFromTop + 1) * cellHeight;
                metadata[i] = new SpriteMetaData
                {
                    name = names[i],
                    rect = new Rect(column * cellWidth, y, cellWidth, cellHeight),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                };
            }

            importer.spritesheet = metadata;
            importer.SaveAndReimport();
        }
    }
}
