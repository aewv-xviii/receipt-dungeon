using UnityEngine;

namespace ReceiptDungeon
{
    public enum CardEffectType
    {
        PointBeam,
        ReceiptSweep,
        CouponSlash,
        PointBomb,
        AutoPay,
        OnePlusOne
    }

    [CreateAssetMenu(menuName = "Receipt Dungeon/Card Definition")]
    public sealed class CardDefinition : ScriptableObject
    {
        public string id;
        public string koreanName;
        public string englishName;
        [TextArea(2, 4)] public string description;
        public float cooldown = 2f;
        public float baseDamage = 10f;
        public float areaRadius = 2f;
        public CardEffectType effectType;
        public Sprite iconSprite;
    }
}
