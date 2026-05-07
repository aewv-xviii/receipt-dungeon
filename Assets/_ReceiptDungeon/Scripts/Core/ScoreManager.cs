using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class ScoreManager : MonoBehaviour
    {
        [SerializeField] private float baseComboDuration = 2.6f;

        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }
        public int KillCount { get; private set; }
        public float ScoreMultiplier { get; private set; } = 1f;
        public float ComboScoreBonus { get; private set; }
        public float ComboDurationBonus { get; private set; }

        private float comboTimer;

        public void ResetScore()
        {
            Score = 0;
            Combo = 0;
            BestCombo = 0;
            KillCount = 0;
            ScoreMultiplier = 1f;
            ComboScoreBonus = 0f;
            ComboDurationBonus = 0f;
            comboTimer = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (comboTimer <= 0f)
            {
                return;
            }

            comboTimer -= deltaTime;
            if (comboTimer <= 0f)
            {
                Combo = 0;
                comboTimer = 0f;
            }
        }

        public void RegisterKill(EnemyDefinition enemyDefinition)
        {
            KillCount++;
            Combo++;
            BestCombo = Mathf.Max(BestCombo, Combo);
            comboTimer = baseComboDuration + ComboDurationBonus;

            var comboMultiplier = 1f + Mathf.Min(Combo, 50) * 0.025f + ComboScoreBonus;
            var gained = Mathf.RoundToInt(enemyDefinition.scoreValue * ScoreMultiplier * comboMultiplier);
            Score += Mathf.Max(1, gained);
        }

        public void AddScoreMultiplier(float amount)
        {
            ScoreMultiplier += Mathf.Max(0f, amount);
        }

        public void AddComboScoreBonus(float amount)
        {
            ComboScoreBonus += Mathf.Max(0f, amount);
        }

        public void AddComboDuration(float amount)
        {
            ComboDurationBonus += Mathf.Max(0f, amount);
        }

        public string GetGrade()
        {
            if (Score >= 12000) return "S";
            if (Score >= 8000) return "A";
            if (Score >= 4500) return "B";
            return "C";
        }

        public string GetTitle()
        {
            if (BestCombo >= 40) return "월급 수호자";
            if (Score >= 9000) return "알뜰 고수";
            if (KillCount >= 45) return "편의점 마스터";
            return "오늘의 정리왕";
        }
    }
}
