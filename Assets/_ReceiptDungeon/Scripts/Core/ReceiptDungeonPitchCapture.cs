using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class ReceiptDungeonPitchCapture : MonoBehaviour
    {
        [SerializeField] private GameManager gameManager;
        [SerializeField] private UpgradeManager upgradeManager;

        private string captureDirectory;

        private void Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            if (!args.Contains("-receiptDungeonCapture"))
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

            captureDirectory = GetArgumentValue(args, "-captureDir");
            if (string.IsNullOrWhiteSpace(captureDirectory))
            {
                captureDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
            }

            Directory.CreateDirectory(captureDirectory);
            Application.runInBackground = true;
            Screen.SetResolution(540, 960, false);
            StartCoroutine(CaptureRoutine());
        }

        private IEnumerator CaptureRoutine()
        {
            Debug.Log("Receipt Dungeon pitch capture started.");
            Time.timeScale = 1f;
            yield return new WaitForSecondsRealtime(0.75f);
            yield return Capture("01_start.png");

            gameManager.BeginRun();
            Time.timeScale = 6f;
            yield return DriveUntil(() => gameManager.IsCombatRunning && gameManager.Timer.Elapsed >= 9f, 8f);
            AutoUseCards(12);
            yield return Capture("02_gameplay.png");

            Time.timeScale = 6f;
            yield return DriveUntil(() => gameManager.State == GameState.UpgradePaused, 8f);
            yield return Capture("03_upgrade.png");

            upgradeManager.ForceSelectFirstForSmoke();
            Time.timeScale = 12f;
            yield return DriveUntil(() => gameManager.State == GameState.Result, 12f);
            yield return Capture("04_result.png");

            Debug.Log("Receipt Dungeon pitch capture completed.");
            Application.Quit(0);
        }

        private IEnumerator DriveUntil(System.Func<bool> done, float timeoutRealtime)
        {
            var start = Time.realtimeSinceStartup;
            var nextUseAt = 0f;
            var slot = 0;
            while (!done())
            {
                if (gameManager.State == GameState.UpgradePaused)
                {
                    upgradeManager.ForceSelectFirstForSmoke();
                    Time.timeScale = 12f;
                    yield return null;
                    continue;
                }

                if (gameManager.IsCombatRunning && Time.realtimeSinceStartup >= nextUseAt)
                {
                    gameManager.Cards.TryUseCard(slot);
                    slot = (slot + 1) % 3;
                    nextUseAt = Time.realtimeSinceStartup + 0.08f;
                }

                if (Time.realtimeSinceStartup - start > timeoutRealtime)
                {
                    Debug.LogError("Receipt Dungeon pitch capture timed out.");
                    Application.Quit(3);
                    yield break;
                }

                yield return null;
            }
        }

        private void AutoUseCards(int count)
        {
            for (var i = 0; i < count; i++)
            {
                gameManager.Cards.TryUseCard(i % 3);
            }
        }

        private IEnumerator Capture(string fileName)
        {
            Time.timeScale = 0f;
            yield return new WaitForEndOfFrame();
            var path = Path.Combine(captureDirectory, fileName);
            CaptureCamera(path);
            Debug.Log("Receipt Dungeon pitch screenshot: " + path);
            yield return new WaitForSecondsRealtime(0.35f);
        }

        private static void CaptureCamera(string path)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                Debug.LogError("Receipt Dungeon pitch capture failed: Main Camera missing.");
                return;
            }

            var renderTexture = new RenderTexture(540, 960, 24, RenderTextureFormat.ARGB32);
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;
            camera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;
            camera.Render();

            var texture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
            texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());

            camera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;
            Destroy(renderTexture);
            Destroy(texture);
        }

        private static string GetArgumentValue(string[] args, string name)
        {
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }

            return string.Empty;
        }
    }
}
