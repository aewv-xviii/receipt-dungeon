using System.Collections;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class CardEffects : MonoBehaviour
    {
        [SerializeField] private Transform hero;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private SimpleVFX effects;
        [SerializeField] private ScreenShake screenShake;

        public float FinalPhaseDamageBonus { get; private set; }
        public float CouponDamageMultiplier { get; private set; } = 1f;
        public float SweepRadiusBonus { get; private set; }
        public float BombRadiusBonus { get; private set; }
        public bool AutoSettlementEnabled { get; private set; }

        private float autoSettlementTimer;

        public void Configure(Transform heroTransform, EnemySpawner enemySpawner, SimpleVFX simpleEffects, ScreenShake shake)
        {
            hero = heroTransform;
            spawner = enemySpawner;
            effects = simpleEffects;
            screenShake = shake;
        }

        private void Update()
        {
            if (!AutoSettlementEnabled || GameManager.Instance == null || !GameManager.Instance.IsCombatRunning)
            {
                return;
            }

            autoSettlementTimer -= Time.deltaTime;
            if (autoSettlementTimer <= 0f)
            {
                autoSettlementTimer = 5f;
                var target = spawner.GetNearestEnemy(hero.position);
                if (target != null)
                {
                    effects.SpawnBeam(hero.position, target.transform.position);
                    target.TakeDamage(18f * GetPhaseDamageMultiplier());
                }
            }
        }

        public void ResetEffects()
        {
            FinalPhaseDamageBonus = 0f;
            CouponDamageMultiplier = 1f;
            SweepRadiusBonus = 0f;
            BombRadiusBonus = 0f;
            AutoSettlementEnabled = false;
            autoSettlementTimer = 5f;
        }

        public void Execute(CardDefinition card)
        {
            if (card == null)
            {
                return;
            }

            switch (card.effectType)
            {
                case CardEffectType.PointBeam:
                    PointBeam(card);
                    break;
                case CardEffectType.ReceiptSweep:
                    ReceiptSweep(card);
                    break;
                case CardEffectType.CouponSlash:
                    CouponSlash(card);
                    break;
                case CardEffectType.PointBomb:
                    PointBomb(card);
                    break;
                case CardEffectType.AutoPay:
                    StartCoroutine(AutoPayRoutine(card));
                    break;
                case CardEffectType.OnePlusOne:
                    break;
            }
        }

        public void AddFinalDamageBoost(float amount)
        {
            FinalPhaseDamageBonus += Mathf.Max(0f, amount);
        }

        public void AddCouponDamage(float amount)
        {
            CouponDamageMultiplier += Mathf.Max(0f, amount);
        }

        public void AddSweepRadius(float amount)
        {
            SweepRadiusBonus += Mathf.Max(0f, amount);
        }

        public void AddBombRadius(float amount)
        {
            BombRadiusBonus += Mathf.Max(0f, amount);
        }

        public void EnableAutoSettlement()
        {
            AutoSettlementEnabled = true;
            autoSettlementTimer = 1f;
        }

        private void PointBeam(CardDefinition card)
        {
            var target = spawner.GetNearestEnemy(hero.position);
            if (target == null)
            {
                effects.SpawnHitSpark(hero.position + Vector3.up);
                return;
            }

            effects.SpawnBeam(hero.position, target.transform.position);
            target.TakeDamage(card.baseDamage * GetPhaseDamageMultiplier());
        }

        private void ReceiptSweep(CardDefinition card)
        {
            var width = 8.6f + SweepRadiusBonus;
            var height = Mathf.Max(1.2f, card.areaRadius);
            effects.SpawnSweep(hero.position + Vector3.up * 0.25f, width, height);
            var targets = spawner.GetEnemiesInSweep(hero.position + Vector3.up * 0.25f, width, height);
            for (var i = 0; i < targets.Count; i++)
            {
                targets[i].TakeDamage(card.baseDamage * GetPhaseDamageMultiplier());
            }
        }

        private void CouponSlash(CardDefinition card)
        {
            var target = spawner.GetHighestHealthEnemy();
            if (target == null)
            {
                effects.SpawnSlash(hero.position + Vector3.up);
                return;
            }

            effects.SpawnSlash(target.transform.position);
            target.TakeDamage(card.baseDamage * CouponDamageMultiplier * GetPhaseDamageMultiplier());
        }

        private void PointBomb(CardDefinition card)
        {
            var radius = card.areaRadius + BombRadiusBonus;
            effects.SpawnExplosion(hero.position, radius);
            screenShake.Shake(0.08f, 0.22f);
            var targets = spawner.GetEnemiesInRadius(hero.position, radius);
            for (var i = 0; i < targets.Count; i++)
            {
                targets[i].TakeDamage(card.baseDamage * GetPhaseDamageMultiplier());
            }
        }

        private IEnumerator AutoPayRoutine(CardDefinition card)
        {
            var elapsed = 0f;
            while (elapsed < 4f && GameManager.Instance != null && GameManager.Instance.IsCombatRunning)
            {
                var target = spawner.GetNearestEnemy(hero.position);
                if (target != null)
                {
                    effects.SpawnBeam(hero.position, target.transform.position);
                    target.TakeDamage(card.baseDamage * 0.72f * GetPhaseDamageMultiplier());
                }

                elapsed += 0.45f;
                yield return new WaitForSeconds(0.45f);
            }
        }

        private float GetPhaseDamageMultiplier()
        {
            if (GameManager.Instance != null && GameManager.Instance.Timer.Remaining <= 15f)
            {
                return 1f + FinalPhaseDamageBonus;
            }

            return 1f;
        }
    }
}
