using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ReceiptDungeon.Editor
{
    public static class ReceiptDungeonDataGenerator
    {
        private const string CardsPath = "Assets/_ReceiptDungeon/ScriptableObjects/Cards";
        private const string EnemiesPath = "Assets/_ReceiptDungeon/ScriptableObjects/Enemies";
        private const string UpgradesPath = "Assets/_ReceiptDungeon/ScriptableObjects/Upgrades";

        public static List<CardDefinition> EnsureCards()
        {
            ReceiptDungeonArtGenerator.EnsureFolder("Assets/_ReceiptDungeon/ScriptableObjects");
            ReceiptDungeonArtGenerator.EnsureFolder(CardsPath);

            var cards = new List<CardDefinition>
            {
                SaveCard("card_point_beam", "point_beam", "적립빔", "Point Beam", "가장 가까운 몬스터를 즉시 공격", 1.35f, 18f, 0f, CardEffectType.PointBeam, "icon_point_beam"),
                SaveCard("card_receipt_sweep", "receipt_sweep", "영수증 정리", "Receipt Sweep", "가로 범위의 생활비를 한 번에 정리", 4.1f, 12f, 1.35f, CardEffectType.ReceiptSweep, "icon_receipt_sweep"),
                SaveCard("card_coupon_slash", "coupon_slash", "할인 쿠폰", "Coupon Slash", "가장 큰 몬스터에게 강한 피해", 3.6f, 34f, 0f, CardEffectType.CouponSlash, "icon_coupon_slash"),
                SaveCard("card_point_bomb", "point_bomb", "포인트 폭탄", "Point Bomb", "중앙 주변을 폭발로 정리", 5.2f, 24f, 2.25f, CardEffectType.PointBomb, "icon_point_bomb"),
                SaveCard("card_auto_pay", "auto_pay", "자동결제", "Auto Pay", "4초 동안 자동으로 적립빔 발사", 7.5f, 13f, 0f, CardEffectType.AutoPay, "icon_auto_pay"),
                SaveCard("card_one_plus_one", "one_plus_one", "1+1 복제", "One Plus One", "직전에 쓴 카드를 두 번 반복", 6.3f, 0f, 0f, CardEffectType.OnePlusOne, "icon_one_plus_one")
            };

            AssetDatabase.SaveAssets();
            return cards;
        }

        public static (List<EnemyDefinition> regular, EnemyDefinition boss) EnsureEnemies()
        {
            ReceiptDungeonArtGenerator.EnsureFolder("Assets/_ReceiptDungeon/ScriptableObjects");
            ReceiptDungeonArtGenerator.EnsureFolder(EnemiesPath);

            var regular = new List<EnemyDefinition>
            {
                SaveEnemy("enemy_coffee_def", "coffee", "커피 몬스터", 16f, 1.7f, 95, false, "enemy_coffee", new Color32(255, 255, 255, 255), new Vector2(0.68f, 0.68f)),
                SaveEnemy("enemy_bag_def", "bag", "편의점 봉투", 21f, 1.45f, 125, false, "enemy_bag", new Color32(255, 255, 255, 255), new Vector2(0.74f, 0.74f)),
                SaveEnemy("enemy_delivery_def", "delivery", "배달 박스", 34f, 1.05f, 190, false, "enemy_delivery", new Color32(255, 255, 255, 255), new Vector2(0.86f, 0.86f)),
                SaveEnemy("enemy_taxi_def", "taxi", "택시 미터", 18f, 2.05f, 150, false, "enemy_taxi", new Color32(255, 255, 255, 255), new Vector2(0.72f, 0.72f)),
                SaveEnemy("enemy_subscription_def", "subscription", "구독 유령", 26f, 1.34f, 175, false, "enemy_subscription", new Color32(255, 255, 255, 255), new Vector2(0.78f, 0.78f)),
                SaveEnemy("enemy_cart_def", "shopping_cart", "쇼핑 카트", 29f, 1.58f, 180, false, "enemy_cart", new Color32(255, 255, 255, 255), new Vector2(0.82f, 0.82f))
            };

            var boss = SaveEnemy("boss_bill_def", "monthly_bill", "월말 청구서 보스", 260f, 0.48f, 1600, true, "boss_bill", new Color32(255, 255, 255, 255), new Vector2(1.35f, 1.35f));
            AssetDatabase.SaveAssets();
            return (regular, boss);
        }

        public static List<UpgradeDefinition> EnsureUpgrades()
        {
            ReceiptDungeonArtGenerator.EnsureFolder("Assets/_ReceiptDungeon/ScriptableObjects");
            ReceiptDungeonArtGenerator.EnsureFolder(UpgradesPath);

            var upgrades = new List<UpgradeDefinition>
            {
                SaveUpgrade("upgrade_coffee_stamp", "coffee_stamp", "커피 스탬프", "콤보 점수 +20%", UpgradeEffectType.ComboScoreBonus, 0.20f, "enemy_coffee"),
                SaveUpgrade("upgrade_one_plus_one", "one_plus_one", "편의점 1+1", "카드 효과 15% 확률로 2회 발동", UpgradeEffectType.DuplicateChance, 0.15f, "icon_one_plus_one"),
                SaveUpgrade("upgrade_delivery_save", "delivery_save", "배달비 절약", "몬스터 이동속도 -15%", UpgradeEffectType.EnemySlow, 0.15f, "enemy_delivery"),
                SaveUpgrade("upgrade_payday", "payday", "월급날", "모든 카드 쿨타임 -10%", UpgradeEffectType.CooldownReduction, 0.10f, "hero_wallet"),
                SaveUpgrade("upgrade_saver_king", "saver_king", "절약왕", "마지막 15초 동안 공격력 +30%", UpgradeEffectType.FinalDamageBoost, 0.30f, "boss_bill"),
                SaveUpgrade("upgrade_point_booster", "point_booster", "포인트 부스터", "점수 획득 +25%", UpgradeEffectType.ScoreMultiplier, 0.25f, "icon_point_beam"),
                SaveUpgrade("upgrade_auto_settlement", "auto_settlement", "자동정산", "5초마다 가장 가까운 몬스터 자동 공격", UpgradeEffectType.AutoSettlement, 1f, "icon_auto_pay"),
                SaveUpgrade("upgrade_frugal_routine", "frugal_routine", "알뜰 루틴", "콤보 유지시간 +1초", UpgradeEffectType.ComboDuration, 1f, "ui_button"),
                SaveUpgrade("upgrade_coupon_book", "coupon_book", "쿠폰북", "할인 쿠폰 피해량 +35%", UpgradeEffectType.CouponDamage, 0.35f, "icon_coupon_slash"),
                SaveUpgrade("upgrade_receipt_master", "receipt_master", "영수증 마스터", "영수증 정리 범위 증가", UpgradeEffectType.SweepRadius, 1.4f, "icon_receipt_sweep"),
                SaveUpgrade("upgrade_bomb_radius", "bomb_radius", "포인트 확산", "포인트 폭탄 범위 증가", UpgradeEffectType.BombRadius, 0.8f, "icon_point_bomb")
            };

            AssetDatabase.SaveAssets();
            return upgrades;
        }

        private static CardDefinition SaveCard(string assetName, string id, string koreanName, string englishName, string description, float cooldown, float damage, float radius, CardEffectType type, string icon)
        {
            var card = LoadOrCreate<CardDefinition>($"{CardsPath}/{assetName}.asset");
            card.id = id;
            card.koreanName = koreanName;
            card.englishName = englishName;
            card.description = description;
            card.cooldown = cooldown;
            card.baseDamage = damage;
            card.areaRadius = radius;
            card.effectType = type;
            card.iconSprite = ReceiptDungeonArtGenerator.LoadSprite(icon);
            EditorUtility.SetDirty(card);
            return card;
        }

        private static EnemyDefinition SaveEnemy(string assetName, string id, string koreanName, float maxHealth, float speed, int score, bool boss, string sprite, Color tint, Vector2 scale)
        {
            var enemy = LoadOrCreate<EnemyDefinition>($"{EnemiesPath}/{assetName}.asset");
            enemy.id = id;
            enemy.koreanName = koreanName;
            enemy.maxHealth = maxHealth;
            enemy.moveSpeed = speed;
            enemy.scoreValue = score;
            enemy.isBoss = boss;
            enemy.sprite = ReceiptDungeonArtGenerator.LoadSprite(sprite);
            enemy.tint = tint;
            enemy.visualScale = scale;
            EditorUtility.SetDirty(enemy);
            return enemy;
        }

        private static UpgradeDefinition SaveUpgrade(string assetName, string id, string koreanName, string description, UpgradeEffectType type, float value, string icon)
        {
            var upgrade = LoadOrCreate<UpgradeDefinition>($"{UpgradesPath}/{assetName}.asset");
            upgrade.id = id;
            upgrade.koreanName = koreanName;
            upgrade.description = description;
            upgrade.effectType = type;
            upgrade.value = value;
            upgrade.iconSprite = ReceiptDungeonArtGenerator.LoadSprite(icon);
            EditorUtility.SetDirty(upgrade);
            return upgrade;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}
