using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class GameplayUI : MonoBehaviour
    {
        [SerializeField] private Text timerText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text comboText;
        [SerializeField] private Text gradeText;

        public void Configure(Text timer, Text score, Text combo, Text grade)
        {
            timerText = timer;
            scoreText = score;
            comboText = combo;
            gradeText = grade;
        }

        public void Refresh(float remaining, ScoreManager score)
        {
            if (timerText != null) timerText.text = Mathf.CeilToInt(remaining).ToString("00") + "초";
            if (scoreText != null) scoreText.text = score.Score.ToString("N0");
            if (comboText != null) comboText.text = score.Combo > 0 ? "COMBO " + score.Combo : "COMBO -";
            if (gradeText != null) gradeText.text = "GRADE " + score.GetGrade();
        }

        public void PulseCombo()
        {
            if (comboText != null)
            {
                comboText.transform.localScale = Vector3.one * 1.18f;
            }
        }

        private void Update()
        {
            if (comboText != null && comboText.transform.localScale.x > 1f)
            {
                comboText.transform.localScale = Vector3.Lerp(comboText.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 8f);
            }
        }
    }
}
