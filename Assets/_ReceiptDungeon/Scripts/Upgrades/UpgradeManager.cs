using System.Collections.Generic;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private List<UpgradeDefinition> upgrades = new List<UpgradeDefinition>();
        [SerializeField] private GameObject modalRoot;
        [SerializeField] private UpgradeChoiceUI[] choiceButtons;

        [SerializeField] private GameManager gameManager;

        public void Configure(List<UpgradeDefinition> definitions, GameObject root, UpgradeChoiceUI[] choices, GameManager owner)
        {
            upgrades = definitions;
            modalRoot = root;
            choiceButtons = choices;
            gameManager = owner;
            Hide();
        }

        public void ShowChoices()
        {
            if (upgrades == null || upgrades.Count == 0)
            {
                gameManager.ResumeAfterUpgrade();
                return;
            }

            modalRoot.SetActive(true);
            var selected = PickThree();
            for (var i = 0; i < choiceButtons.Length; i++)
            {
                choiceButtons[i].Bind(selected[i], SelectUpgrade);
            }
        }

        public void Hide()
        {
            if (modalRoot != null)
            {
                modalRoot.SetActive(false);
            }
        }

        public void ForceSelectFirstForSmoke()
        {
            if (upgrades == null || upgrades.Count == 0)
            {
                gameManager.ResumeAfterUpgrade();
                return;
            }

            ApplyUpgrade(upgrades[0]);
            Hide();
            gameManager.ResumeAfterUpgrade();
        }

        private void SelectUpgrade(UpgradeDefinition upgrade)
        {
            ApplyUpgrade(upgrade);
            Hide();
            gameManager.ResumeAfterUpgrade();
        }

        private void ApplyUpgrade(UpgradeDefinition upgrade)
        {
            switch (upgrade.effectType)
            {
                case UpgradeEffectType.ComboScoreBonus:
                    gameManager.Score.AddComboScoreBonus(upgrade.value);
                    break;
                case UpgradeEffectType.DuplicateChance:
                    gameManager.Cards.AddDuplicateChance(upgrade.value);
                    break;
                case UpgradeEffectType.EnemySlow:
                    gameManager.Spawner.AddSlow(upgrade.value);
                    break;
                case UpgradeEffectType.CooldownReduction:
                    gameManager.Cards.ReduceCooldown(upgrade.value);
                    break;
                case UpgradeEffectType.FinalDamageBoost:
                    gameManager.CardEffects.AddFinalDamageBoost(upgrade.value);
                    break;
                case UpgradeEffectType.ScoreMultiplier:
                    gameManager.Score.AddScoreMultiplier(upgrade.value);
                    break;
                case UpgradeEffectType.AutoSettlement:
                    gameManager.CardEffects.EnableAutoSettlement();
                    break;
                case UpgradeEffectType.ComboDuration:
                    gameManager.Score.AddComboDuration(upgrade.value);
                    break;
                case UpgradeEffectType.CouponDamage:
                    gameManager.CardEffects.AddCouponDamage(upgrade.value);
                    break;
                case UpgradeEffectType.SweepRadius:
                    gameManager.CardEffects.AddSweepRadius(upgrade.value);
                    break;
                case UpgradeEffectType.BombRadius:
                    gameManager.CardEffects.AddBombRadius(upgrade.value);
                    break;
            }
        }

        private UpgradeDefinition[] PickThree()
        {
            var result = new UpgradeDefinition[3];
            var pool = new List<UpgradeDefinition>(upgrades);
            for (var i = 0; i < result.Length; i++)
            {
                var index = Random.Range(0, pool.Count);
                result[i] = pool[index];
                pool.RemoveAt(index);
                if (pool.Count == 0)
                {
                    pool.AddRange(upgrades);
                }
            }

            return result;
        }
    }
}
