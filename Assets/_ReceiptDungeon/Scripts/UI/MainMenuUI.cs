using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Button startButton;

        public void Initialize(GameManager gameManager)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(gameManager.BeginRun);
        }
    }
}
