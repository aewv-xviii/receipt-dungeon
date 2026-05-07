using System.Collections;
using System.Linq;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class ReceiptDungeonSmokeRunner : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private UpgradeManager upgradeManager;

        private void Start()
        {
            if (!System.Environment.GetCommandLineArgs().Contains("-receiptDungeonSmoke"))
            {
                enabled = false;
                return;
            }

            if (gameManager == null)
            {
                gameManager = GameManager.Instance;
            }

            if (upgradeManager == null)
            {
                upgradeManager = FindObjectOfType<UpgradeManager>();
            }

            StartCoroutine(SmokeRoutine());
        }

        private IEnumerator SmokeRoutine()
        {
            yield return null;
            Debug.Log("Receipt Dungeon smoke run started.");
            gameManager.BeginRun();
            Time.timeScale = 16f;

            var realStart = Time.realtimeSinceStartup;
            var nextCardAt = 0f;
            var cardSlot = 0;

            while (Time.realtimeSinceStartup - realStart < 20f)
            {
                if (gameManager.State == GameState.UpgradePaused)
                {
                    upgradeManager.ForceSelectFirstForSmoke();
                }
                else
                {
                    Time.timeScale = 16f;
                }

                if (gameManager.IsCombatRunning && Time.realtimeSinceStartup >= nextCardAt)
                {
                    gameManager.Cards.TryUseCard(cardSlot);
                    cardSlot = (cardSlot + 1) % 3;
                    nextCardAt = Time.realtimeSinceStartup + 0.07f;
                }

                if (gameManager.State == GameState.Result)
                {
                    Debug.Log("Receipt Dungeon smoke run reached result screen.");
                    yield return null;
                    Application.Quit(0);
                    yield break;
                }

                yield return null;
            }

            Debug.LogError("Receipt Dungeon smoke run timed out before result screen.");
            Application.Quit(2);
        }
    }
}
