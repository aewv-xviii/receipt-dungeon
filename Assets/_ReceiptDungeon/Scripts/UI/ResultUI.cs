using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class ResultUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text gradeText;
        [SerializeField] private Text titleText;
        [SerializeField] private Text detailText;
        [SerializeField] private Text missionText;
        [SerializeField] private Button replayButton;

        public void Configure(GameObject resultRoot, Text score, Text grade, Text title, Text detail, Text mission, Button replay)
        {
            root = resultRoot;
            scoreText = score;
            gradeText = grade;
            titleText = title;
            detailText = detail;
            missionText = mission;
            replayButton = replay;
        }

        public void Initialize(GameManager gameManager)
        {
            replayButton.onClick.RemoveAllListeners();
            replayButton.onClick.AddListener(gameManager.BeginRun);
            Hide();
        }

        public void Show(ScoreManager score)
        {
            root.SetActive(true);
            if (scoreText != null) scoreText.text = score.Score.ToString("N0");
            if (gradeText != null) gradeText.text = "등급 " + score.GetGrade();
            if (titleText != null) titleText.text = score.GetTitle();
            if (detailText != null) detailText.text = $"처치 {score.KillCount} / 최고 콤보 {score.BestCombo}";
            if (missionText != null)
            {
                missionText.text = "오늘의 플레이 미션 완료\n포인트 지급 연동 영역\n실제 포인트 지급은 서버 정책에 따라 처리됩니다.";
            }

            root.transform.localScale = Vector3.one * 0.9f;
        }

        public void Hide()
        {
            if (root != null)
            {
                root.SetActive(false);
            }
        }

        private void Update()
        {
            if (root != null && root.activeSelf && root.transform.localScale.x < 1f)
            {
                root.transform.localScale = Vector3.Lerp(root.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 7f);
            }
        }
    }
}
