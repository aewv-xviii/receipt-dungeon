using UnityEngine;

namespace ReceiptDungeon
{
    public enum UpgradeEffectType
    {
        ComboScoreBonus,
        DuplicateChance,
        EnemySlow,
        CooldownReduction,
        FinalDamageBoost,
        ScoreMultiplier,
        AutoSettlement,
        ComboDuration,
        CouponDamage,
        SweepRadius,
        BombRadius
    }

    [CreateAssetMenu(menuName = "Receipt Dungeon/Upgrade Definition")]
    public sealed class UpgradeDefinition : ScriptableObject
    {
        public string id;
        public string koreanName;
        [TextArea(2, 4)] public string description;
        public UpgradeEffectType effectType;
        public float value = 0.1f;
        public Sprite iconSprite;
    }
}
