using System.Collections;
using UnityEngine;

namespace ReceiptDungeon
{
    public enum GameState
    {
        Menu,
        Tutorial,
        Playing,
        UpgradePaused,
        BossPhase,
        Result
    }

    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private RunTimer timer;
        [SerializeField] private ScoreManager score;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private CardController cards;
        [SerializeField] private CardEffects cardEffects;
        [SerializeField] private UpgradeManager upgradeManager;
        [SerializeField] private GameplayUI gameplayUI;
        [SerializeField] private ResultUI resultUI;
        [SerializeField] private SimpleVFX effects;
        [SerializeField] private ScreenShake screenShake;
        [SerializeField] private Transform hero;
        [SerializeField] private GameObject startOverlay;
        [SerializeField] private GameObject tutorialOverlay;
        [SerializeField] private GameObject bossWarningOverlay;
        [SerializeField] private float runDuration = 60f;

        private readonly float[] upgradeTimes = { 15f, 30f, 45f };
        private int nextUpgradeIndex;
        private bool bossStarted;
        private Coroutine bossWarningRoutine;

        public static GameManager Instance { get; private set; }
        public GameState State { get; private set; } = GameState.Menu;
        public RunTimer Timer => timer;
        public ScoreManager Score => score;
        public EnemySpawner Spawner => spawner;
        public CardController Cards => cards;
        public CardEffects CardEffects => cardEffects;
        public SimpleVFX Effects => effects;
        public bool IsCombatRunning => State == GameState.Playing || State == GameState.BossPhase;

        public void Configure(
            RunTimer runTimer,
            ScoreManager scoreManager,
            EnemySpawner enemySpawner,
            CardController cardController,
            CardEffects effectsController,
            UpgradeManager upgrades,
            GameplayUI gameplay,
            ResultUI result,
            SimpleVFX simpleEffects,
            ScreenShake shake,
            Transform heroTransform,
            GameObject start,
            GameObject tutorial,
            GameObject bossWarning)
        {
            timer = runTimer;
            score = scoreManager;
            spawner = enemySpawner;
            cards = cardController;
            cardEffects = effectsController;
            upgradeManager = upgrades;
            gameplayUI = gameplay;
            resultUI = result;
            effects = simpleEffects;
            screenShake = shake;
            hero = heroTransform;
            startOverlay = start;
            tutorialOverlay = tutorial;
            bossWarningOverlay = bossWarning;
        }

        private void Awake()
        {
            Instance = this;
            timer.Configure(runDuration);
        }

        private void Start()
        {
            EnterMenu();
        }

        private void Update()
        {
            if (State == GameState.Menu && PointerDownThisFrame())
            {
                BeginRun();
                return;
            }

            if (!IsCombatRunning)
            {
                return;
            }

            timer.Tick(Time.deltaTime);
            score.Tick(Time.deltaTime);
            gameplayUI.Refresh(timer.Remaining, score);

            if (nextUpgradeIndex < upgradeTimes.Length && timer.Elapsed >= upgradeTimes[nextUpgradeIndex])
            {
                nextUpgradeIndex++;
                PauseForUpgrade();
                return;
            }

            if (!bossStarted && timer.Elapsed >= 50f)
            {
                BeginBossPhase();
            }

            if (timer.Elapsed >= timer.Duration)
            {
                EndRun();
            }
        }

        public void BeginRun()
        {
            Time.timeScale = 1f;
            timer.ResetTimer();
            score.ResetScore();
            spawner.ResetSpawner();
            cards.ResetCards();
            cardEffects.ResetEffects();
            nextUpgradeIndex = 0;
            bossStarted = false;

            startOverlay.SetActive(false);
            resultUI.Hide();
            bossWarningOverlay.SetActive(false);
            tutorialOverlay.SetActive(true);
            gameplayUI.gameObject.SetActive(true);
            gameplayUI.Refresh(timer.Remaining, score);
            State = GameState.Tutorial;
            StartCoroutine(TutorialRoutine());
        }

        public void ResumeAfterUpgrade()
        {
            Time.timeScale = 1f;
            State = bossStarted ? GameState.BossPhase : GameState.Playing;
        }

        public void OnEnemyReachedHero(EnemyController enemy)
        {
            screenShake.Shake(enemy.IsBoss ? 0.1f : 0.045f, 0.16f);
            effects.SpawnHitSpark(hero.position + Vector3.up * 0.25f);
        }

        public void ReportMissionComplete()
        {
            Debug.Log("ReceiptDungeon mission complete placeholder. Server-side validation should own real point issuance.");
        }

        private IEnumerator TutorialRoutine()
        {
            yield return new WaitForSeconds(3f);
            tutorialOverlay.SetActive(false);
            State = GameState.Playing;
        }

        private void EnterMenu()
        {
            Time.timeScale = 1f;
            State = GameState.Menu;
            startOverlay.SetActive(true);
            tutorialOverlay.SetActive(false);
            bossWarningOverlay.SetActive(false);
            resultUI.Hide();
            gameplayUI.gameObject.SetActive(false);
            gameplayUI.Refresh(runDuration, score);
        }

        private void PauseForUpgrade()
        {
            State = GameState.UpgradePaused;
            Time.timeScale = 0f;
            upgradeManager.ShowChoices();
        }

        private void BeginBossPhase()
        {
            bossStarted = true;
            State = GameState.BossPhase;
            spawner.SpawnBoss();
            if (bossWarningRoutine != null)
            {
                StopCoroutine(bossWarningRoutine);
            }

            bossWarningRoutine = StartCoroutine(BossWarningRoutine());
        }

        private IEnumerator BossWarningRoutine()
        {
            bossWarningOverlay.SetActive(true);
            yield return new WaitForSeconds(1.4f);
            bossWarningOverlay.SetActive(false);
        }

        private static bool PointerDownThisFrame()
        {
            if (Input.GetMouseButtonDown(0))
            {
                return true;
            }

            for (var i = 0; i < Input.touchCount; i++)
            {
                if (Input.GetTouch(i).phase == TouchPhase.Began)
                {
                    return true;
                }
            }

            return false;
        }

        private void EndRun()
        {
            State = GameState.Result;
            Time.timeScale = 1f;
            ReportMissionComplete();
            spawner.ResetSpawner();
            gameplayUI.gameObject.SetActive(false);
            resultUI.Show(score);
            bossWarningOverlay.SetActive(false);
        }
    }
}
