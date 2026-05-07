using UnityEngine;

namespace ReceiptDungeon
{
    [CreateAssetMenu(menuName = "Receipt Dungeon/Enemy Definition")]
    public sealed class EnemyDefinition : ScriptableObject
    {
        public string id;
        public string koreanName;
        public float maxHealth = 10f;
        public float moveSpeed = 1.5f;
        public int scoreValue = 100;
        public bool isBoss;
        public Sprite sprite;
        public Color tint = Color.white;
        public Vector2 visualScale = Vector2.one;
    }
}
