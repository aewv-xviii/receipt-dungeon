using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ReceiptDungeon.Editor
{
    public static class ReceiptDungeonValidator
    {
        private const string ScenePath = "Assets/_ReceiptDungeon/Scenes/Main.unity";

        [MenuItem("Tools/Receipt Dungeon/Run Validation")]
        public static void RunValidation()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath);
            var gameManager = Object.FindObjectOfType<GameManager>();
            var cardButtons = Object.FindObjectsOfType<CardButtonUI>(true);
            var choices = Object.FindObjectsOfType<UpgradeChoiceUI>(true);
            var enemies = AssetDatabase.FindAssets("t:EnemyDefinition", new[] { "Assets/_ReceiptDungeon/ScriptableObjects/Enemies" });
            var cards = AssetDatabase.FindAssets("t:CardDefinition", new[] { "Assets/_ReceiptDungeon/ScriptableObjects/Cards" });
            var upgrades = AssetDatabase.FindAssets("t:UpgradeDefinition", new[] { "Assets/_ReceiptDungeon/ScriptableObjects/Upgrades" });
            var buildScene = EditorBuildSettings.scenes.FirstOrDefault(x => x.path == ScenePath && x.enabled);

            if (!scene.IsValid()) throw new System.Exception("Main scene could not be opened.");
            if (gameManager == null) throw new System.Exception("GameManager missing from Main scene.");
            if (cardButtons.Length != 3) throw new System.Exception("Expected exactly 3 CardButtonUI instances.");
            if (choices.Length != 3) throw new System.Exception("Expected exactly 3 UpgradeChoiceUI instances.");
            if (cards.Length < 6) throw new System.Exception("Expected at least 6 card definitions.");
            if (enemies.Length < 7) throw new System.Exception("Expected at least 7 enemy definitions including boss.");
            if (upgrades.Length < 10) throw new System.Exception("Expected at least 10 upgrade definitions.");
            if (buildScene == null) throw new System.Exception("Main scene is not enabled in Build Settings.");

            Debug.Log("Receipt Dungeon validation passed: scene, UI, data assets, and build settings are present.");
        }
    }
}
