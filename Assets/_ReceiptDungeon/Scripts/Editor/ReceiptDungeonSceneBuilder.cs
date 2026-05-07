using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ReceiptDungeon.Editor
{
    public static class ReceiptDungeonSceneBuilder
    {
        private const string ScenePath = "Assets/_ReceiptDungeon/Scenes/Main.unity";

        [MenuItem("Tools/Receipt Dungeon/Build Demo Scene")]
        public static void BuildDemoScene()
        {
            ReceiptDungeonArtGenerator.GenerateProceduralArt();
            ReceiptDungeonAIAssetImporter.ImportAll();
            var cards = ReceiptDungeonDataGenerator.EnsureCards();
            var enemies = ReceiptDungeonDataGenerator.EnsureEnemies();
            var upgrades = ReceiptDungeonDataGenerator.EnsureUpgrades();
            ReceiptDungeonArtGenerator.EnsureFolder("Assets/_ReceiptDungeon/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "Main";

            var font = LoadUiFont();
            var panelSprite = ReceiptDungeonArtGenerator.LoadSprite("ui_panel");
            var cardSprite = ReceiptDungeonArtGenerator.LoadSprite("ui_card");
            var buttonSprite = ReceiptDungeonArtGenerator.LoadSprite("ui_button");
            var darkPillSprite = ReceiptDungeonArtGenerator.LoadSprite("ui_dark_pill");
            var circleSprite = ReceiptDungeonArtGenerator.LoadSprite("vfx_circle");
            var squareSprite = ReceiptDungeonArtGenerator.LoadSprite("vfx_square");
            var starSprite = ReceiptDungeonArtGenerator.LoadSprite("vfx_star");

            var cameraObject = new GameObject("Main Camera");
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 9.6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(14, 28, 52, 255);
            cameraObject.tag = "MainCamera";
            var screenShake = cameraObject.AddComponent<ScreenShake>();

            CreateBackground(camera);
            var hero = CreateHero();

            var systems = new GameObject("Systems");
            var timer = systems.AddComponent<RunTimer>();
            var score = systems.AddComponent<ScoreManager>();
            var spawner = systems.AddComponent<EnemySpawner>();
            var simpleVfx = systems.AddComponent<SimpleVFX>();
            var cardEffects = systems.AddComponent<CardEffects>();
            var cardController = systems.AddComponent<CardController>();
            var upgradeManager = systems.AddComponent<UpgradeManager>();
            var gameManager = systems.AddComponent<GameManager>();
            systems.AddComponent<ReceiptDungeonSmokeRunner>();
            systems.AddComponent<ReceiptDungeonPitchCapture>();
            simpleVfx.Configure(circleSprite, squareSprite, starSprite, font);
            spawner.Configure(enemies.regular, enemies.boss, hero.transform, ReceiptDungeonArtGenerator.LoadSprite("enemy_bag"), font, squareSprite);
            cardEffects.Configure(hero.transform, spawner, simpleVfx, screenShake);

            var canvas = CreateCanvas(camera);
            var gameplayUi = CreateGameplayUi(canvas.transform, font, darkPillSprite);
            CreateBossHealthUi(canvas.transform, font, darkPillSprite, spawner);
            var startOverlay = CreateStartOverlay(canvas.transform, font, panelSprite, buttonSprite, gameManager);
            var tutorialOverlay = CreateTutorialOverlay(canvas.transform, font, panelSprite);
            var bossWarning = CreateBossWarning(canvas.transform, font);
            var cardButtons = CreateCardButtons(gameplayUi.transform, font);
            var upgradeUi = CreateUpgradeModal(canvas.transform, font, panelSprite, cardSprite, upgrades, upgradeManager);
            var resultUi = CreateResultModal(canvas.transform, font, panelSprite, buttonSprite, gameManager);

            cardController.Configure(cards, cardButtons, cardEffects);
            upgradeManager.Configure(upgrades, upgradeUi.root, upgradeUi.choices, gameManager);
            gameManager.Configure(
                timer,
                score,
                spawner,
                cardController,
                cardEffects,
                upgradeManager,
                gameplayUi,
                resultUi,
                simpleVfx,
                screenShake,
                hero.transform,
                startOverlay,
                tutorialOverlay,
                bossWarning);

            tutorialOverlay.SetActive(false);
            bossWarning.SetActive(false);
            upgradeUi.root.SetActive(false);
            resultUi.Hide();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Receipt Dungeon demo scene generated at " + ScenePath);
        }

        private static void CreateBackground(Camera camera)
        {
            var bg = new GameObject("Night Receipt Street Background");
            var renderer = bg.AddComponent<SpriteRenderer>();
            renderer.sprite = ReceiptDungeonArtGenerator.LoadSprite("bg_receipts");
            renderer.sortingOrder = -100;
            bg.transform.position = Vector3.zero;
            if (renderer.sprite != null)
            {
                var cameraHeight = camera.orthographicSize * 2f;
                var cameraWidth = cameraHeight * 9f / 16f;
                var bounds = renderer.sprite.bounds.size;
                var scale = Mathf.Max(cameraWidth / bounds.x, cameraHeight / bounds.y) * 1.03f;
                bg.transform.localScale = Vector3.one * scale;
            }
            else
            {
                bg.transform.localScale = new Vector3(5.45f, 9.9f, 1f);
            }
        }

        private static GameObject CreateHero()
        {
            var hero = new GameObject("Wallet Hero");
            hero.transform.position = new Vector3(-2.45f, -2.55f, 0f);
            hero.transform.localScale = Vector3.one * 1.42f;
            var renderer = hero.AddComponent<SpriteRenderer>();
            renderer.sprite = ReceiptDungeonArtGenerator.LoadSprite("hero_wallet");
            renderer.sortingOrder = 20;
            hero.AddComponent<IdleBob>();
            return hero;
        }

        private static Canvas CreateCanvas(Camera camera)
        {
            var canvasObject = new GameObject("Canvas", typeof(RectTransform));
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 1000;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
            return canvas;
        }

        private static Font LoadUiFont()
        {
            const string fontPath = "Assets/_ReceiptDungeon/Fonts/NotoSansKR-VF.ttf";
            var font = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            if (font != null)
            {
                return font;
            }

            return Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Arial" }, 36);
        }

        private static GameplayUI CreateGameplayUi(Transform parent, Font font, Sprite darkPillSprite)
        {
            var root = new GameObject("Gameplay HUD", typeof(RectTransform));
            root.transform.SetParent(parent, false);
            SetRect(root.GetComponent<RectTransform>(), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var pause = CreateImage("Pause Pill", root.transform, darkPillSprite, new Color32(16, 27, 45, 242));
            SetRect(pause.rectTransform, new Vector2(0.035f, 0.935f), new Vector2(0.105f, 0.982f), Vector2.zero, Vector2.zero);
            var pauseText = CreateText("Pause Icon", pause.transform, "II", 34, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(pauseText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var timerPill = CreateImage("Timer Pill", root.transform, darkPillSprite, new Color32(16, 27, 45, 244));
            SetRect(timerPill.rectTransform, new Vector2(0.165f, 0.936f), new Vector2(0.405f, 0.982f), Vector2.zero, Vector2.zero);
            var timer = CreateText("Timer", timerPill.transform, "60초", 43, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(timer.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var wavePill = CreateImage("Wave Pill", root.transform, darkPillSprite, new Color32(16, 27, 45, 244));
            SetRect(wavePill.rectTransform, new Vector2(0.44f, 0.936f), new Vector2(0.61f, 0.982f), Vector2.zero, Vector2.zero);
            var grade = CreateText("Grade", wavePill.transform, "GRADE C", 30, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(grade.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var scorePill = CreateImage("Score Pill", root.transform, darkPillSprite, new Color32(16, 27, 45, 244));
            SetRect(scorePill.rectTransform, new Vector2(0.685f, 0.936f), new Vector2(0.965f, 0.982f), Vector2.zero, Vector2.zero);
            var score = CreateText("Score", scorePill.transform, "0", 39, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(score.rectTransform, new Vector2(0.2f, 0f), Vector2.one, Vector2.zero, new Vector2(-22f, 0f));
            var coin = CreateImage("Point Coin", scorePill.transform, ReceiptDungeonArtGenerator.LoadSprite("icon_point_bomb"), Color.white);
            SetRect(coin.rectTransform, new Vector2(0.04f, 0.12f), new Vector2(0.19f, 0.88f), Vector2.zero, Vector2.zero);

            var comboPanel = CreateImage("Combo Score Panel", root.transform, darkPillSprite, new Color32(16, 27, 45, 210));
            SetRect(comboPanel.rectTransform, new Vector2(0.035f, 0.70f), new Vector2(0.285f, 0.815f), Vector2.zero, Vector2.zero);
            var comboLabel = CreateText("Combo Label", comboPanel.transform, "콤보", 29, TextAnchor.MiddleLeft, font, Color.white);
            SetRect(comboLabel.rectTransform, new Vector2(0.08f, 0.48f), new Vector2(0.46f, 0.96f), Vector2.zero, Vector2.zero);
            var combo = CreateText("Combo", comboPanel.transform, "COMBO -", 48, TextAnchor.MiddleLeft, font, Color.white);
            SetRect(combo.rectTransform, new Vector2(0.36f, 0.48f), new Vector2(0.96f, 0.96f), Vector2.zero, Vector2.zero);
            var smallScoreLabel = CreateText("Small Score Label", comboPanel.transform, "점수", 27, TextAnchor.MiddleLeft, font, Color.white);
            SetRect(smallScoreLabel.rectTransform, new Vector2(0.08f, 0.04f), new Vector2(0.40f, 0.50f), Vector2.zero, Vector2.zero);
            var scoreEcho = CreateText("Score Echo", comboPanel.transform, "POINT +0%", 25, TextAnchor.MiddleLeft, font, new Color32(132, 237, 90, 255));
            SetRect(scoreEcho.rectTransform, new Vector2(0.35f, 0.04f), new Vector2(0.96f, 0.50f), Vector2.zero, Vector2.zero);

            var progress = CreateImage("Run Progress Track", root.transform, darkPillSprite, new Color32(16, 27, 45, 210));
            SetRect(progress.rectTransform, new Vector2(0.19f, 0.875f), new Vector2(0.90f, 0.918f), Vector2.zero, Vector2.zero);
            var fill = CreateImage("Gold Track", progress.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), new Color32(255, 205, 45, 255));
            SetRect(fill.rectTransform, new Vector2(0.02f, 0.34f), new Vector2(0.98f, 0.66f), Vector2.zero, Vector2.zero);
            var marks = new[] { 0.25f, 0.5f, 0.75f, 0.965f };
            var labels = new[] { "15s", "30s", "45s", "60s" };
            for (var i = 0; i < marks.Length; i++)
            {
                var x = marks[i];
                var marker = CreateImage("Milestone " + labels[i], progress.transform, ReceiptDungeonArtGenerator.LoadSprite(i == 3 ? "boss_bill" : "vfx_star"), Color.white);
                SetRect(marker.rectTransform, new Vector2(x - 0.035f, 0.48f), new Vector2(x + 0.035f, 1.18f), Vector2.zero, Vector2.zero);
                var label = CreateText("Milestone Label " + labels[i], progress.transform, labels[i], 24, TextAnchor.MiddleCenter, font, Color.white);
                SetRect(label.rectTransform, new Vector2(x - 0.06f, -0.32f), new Vector2(x + 0.06f, 0.30f), Vector2.zero, Vector2.zero);
            }

            var hpBack = CreateImage("Hero HP Back", root.transform, darkPillSprite, new Color32(16, 27, 45, 230));
            SetRect(hpBack.rectTransform, new Vector2(0.045f, 0.315f), new Vector2(0.315f, 0.355f), Vector2.zero, Vector2.zero);
            var heart = CreateText("Heart", hpBack.transform, "♥", 30, TextAnchor.MiddleCenter, font, new Color32(255, 89, 94, 255));
            SetRect(heart.rectTransform, new Vector2(0.03f, 0f), new Vector2(0.19f, 1f), Vector2.zero, Vector2.zero);
            var hpTrack = CreateImage("Hero HP Track", hpBack.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), new Color32(28, 41, 55, 255));
            SetRect(hpTrack.rectTransform, new Vector2(0.20f, 0.22f), new Vector2(0.94f, 0.78f), Vector2.zero, Vector2.zero);
            var hpFill = CreateImage("Hero HP Fill", hpTrack.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), new Color32(91, 222, 74, 255));
            SetRect(hpFill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var hpText = CreateText("Hero HP Text", hpTrack.transform, "100/100", 24, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(hpText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var upgradeStrip = CreateImage("Next Upgrade Strip", root.transform, darkPillSprite, new Color32(15, 27, 45, 232));
            SetRect(upgradeStrip.rectTransform, new Vector2(0.02f, 0.365f), new Vector2(0.83f, 0.438f), Vector2.zero, Vector2.zero);
            var nextLabel = CreateText("Next Upgrade Label", upgradeStrip.transform, "다음 업그레이드\n15s", 28, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(nextLabel.rectTransform, new Vector2(0.015f, 0.08f), new Vector2(0.19f, 0.92f), Vector2.zero, Vector2.zero);

            var chipSprites = new[]
            {
                ReceiptDungeonArtGenerator.LoadSprite("ui_gold_card"),
                ReceiptDungeonArtGenerator.LoadSprite("ui_green_card"),
                ReceiptDungeonArtGenerator.LoadSprite("ui_card")
            };
            var chipIcons = new[]
            {
                ReceiptDungeonArtGenerator.LoadSprite("enemy_coffee"),
                ReceiptDungeonArtGenerator.LoadSprite("icon_one_plus_one"),
                ReceiptDungeonArtGenerator.LoadSprite("enemy_delivery")
            };
            var chipNames = new[] { "커피 스탬프", "편의점 1+1", "배달비 절약" };
            for (var i = 0; i < 3; i++)
            {
                var x0 = 0.205f + i * 0.258f;
                var chip = CreateImage("Upgrade Preview " + i, upgradeStrip.transform, chipSprites[i], Color.white);
                SetRect(chip.rectTransform, new Vector2(x0, 0.12f), new Vector2(x0 + 0.235f, 0.88f), Vector2.zero, Vector2.zero);
                var icon = CreateImage("Icon", chip.transform, chipIcons[i], Color.white);
                SetRect(icon.rectTransform, new Vector2(0.04f, 0.18f), new Vector2(0.30f, 0.82f), Vector2.zero, Vector2.zero);
                var name = CreateText("Name", chip.transform, chipNames[i], 23, TextAnchor.MiddleCenter, font, new Color32(30, 35, 47, 255));
                SetRect(name.rectTransform, new Vector2(0.28f, 0.30f), new Vector2(0.98f, 0.82f), Vector2.zero, Vector2.zero);
                var stars = CreateText("Stars", chip.transform, "★☆", 21, TextAnchor.MiddleCenter, font, new Color32(255, 214, 73, 255));
                SetRect(stars.rectTransform, new Vector2(0.32f, 0.06f), new Vector2(0.94f, 0.34f), Vector2.zero, Vector2.zero);
            }

            var buffIcons = new[]
            {
                ReceiptDungeonArtGenerator.LoadSprite("icon_auto_pay"),
                ReceiptDungeonArtGenerator.LoadSprite("icon_point_bomb")
            };
            var buffText = new[] { "행운!\n3", "저금통!\n2" };
            for (var i = 0; i < 2; i++)
            {
                var y0 = 0.43f - i * 0.078f;
                var buff = CreateImage("Buff Chip " + i, root.transform, darkPillSprite, new Color32(18, 31, 52, 232));
                SetRect(buff.rectTransform, new Vector2(0.845f, y0), new Vector2(0.975f, y0 + 0.066f), Vector2.zero, Vector2.zero);
                var icon = CreateImage("Icon", buff.transform, buffIcons[i], Color.white);
                SetRect(icon.rectTransform, new Vector2(0.05f, 0.14f), new Vector2(0.36f, 0.86f), Vector2.zero, Vector2.zero);
                var label = CreateText("Label", buff.transform, buffText[i], 20, TextAnchor.MiddleLeft, font, Color.white);
                SetRect(label.rectTransform, new Vector2(0.38f, 0.05f), new Vector2(0.98f, 0.95f), Vector2.zero, Vector2.zero);
            }

            var ui = root.AddComponent<GameplayUI>();
            ui.Configure(timer, score, combo, grade);
            return ui;
        }

        private static BossHealthUI CreateBossHealthUi(Transform parent, Font font, Sprite panelSprite, EnemySpawner spawner)
        {
            var rootImage = CreateImage("Boss Health", parent, panelSprite, new Color32(255, 255, 255, 235));
            SetRect(rootImage.rectTransform, new Vector2(0.12f, 0.815f), new Vector2(0.88f, 0.855f), Vector2.zero, Vector2.zero);

            var fillBack = CreateImage("Track", rootImage.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), new Color32(226, 236, 244, 255));
            SetRect(fillBack.rectTransform, new Vector2(0.05f, 0.18f), new Vector2(0.95f, 0.52f), Vector2.zero, Vector2.zero);
            var fill = CreateImage("Fill", fillBack.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), new Color32(255, 92, 82, 255));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            SetRect(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var label = CreateText("Label", rootImage.transform, "월말 청구서 보스", 24, TextAnchor.MiddleCenter, font, new Color32(52, 73, 94, 255));
            SetRect(label.rectTransform, new Vector2(0f, 0.50f), new Vector2(1f, 0.95f), Vector2.zero, Vector2.zero);

            var ui = rootImage.gameObject.AddComponent<BossHealthUI>();
            ui.Configure(spawner, rootImage.gameObject, fill, label);
            return ui;
        }

        private static GameObject CreateStartOverlay(Transform parent, Font font, Sprite panelSprite, Sprite buttonSprite, GameManager gameManager)
        {
            var root = CreateOverlayRoot("Start Overlay", parent, new Color32(255, 250, 228, 255));
            var title = CreateText("Title", root.transform, "오늘의 영수증 던전", 78, TextAnchor.MiddleCenter, font, new Color32(35, 55, 74, 255));
            SetRect(title.rectTransform, new Vector2(0f, 0.65f), new Vector2(1f, 0.84f), new Vector2(60f, 0f), new Vector2(-60f, 0f));
            var subtitle = CreateText("Subtitle", root.transform, "60초 동안 생활비 몬스터를 정리하세요", 38, TextAnchor.MiddleCenter, font, new Color32(78, 101, 124, 255));
            SetRect(subtitle.rectTransform, new Vector2(0f, 0.56f), new Vector2(1f, 0.65f), new Vector2(80f, 0f), new Vector2(-80f, 0f));

            var badge = CreateImage("Mascot Badge", root.transform, panelSprite, Color.white);
            SetRect(badge.rectTransform, new Vector2(0.28f, 0.35f), new Vector2(0.72f, 0.55f), Vector2.zero, Vector2.zero);
            var heroIcon = CreateImage("Hero Icon", badge.transform, ReceiptDungeonArtGenerator.LoadSprite("hero_wallet"), Color.white);
            SetRect(heroIcon.rectTransform, new Vector2(0.24f, 0.08f), new Vector2(0.76f, 0.92f), Vector2.zero, Vector2.zero);

            var startButton = CreateButton("Start Button", root.transform, "1판 하고 미션 완료", font, buttonSprite, new Color32(38, 57, 76, 255), 48);
            SetRect(startButton.GetComponent<RectTransform>(), new Vector2(0.14f, 0.18f), new Vector2(0.86f, 0.27f), Vector2.zero, Vector2.zero);
            startButton.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(startButton.onClick, gameManager.BeginRun);
            return root;
        }

        private static GameObject CreateTutorialOverlay(Transform parent, Font font, Sprite panelSprite)
        {
            var root = CreateOverlayRoot("Tutorial Overlay", parent, new Color32(0, 0, 0, 84));
            var panel = CreateImage("Tutorial Panel", root.transform, panelSprite, new Color32(255, 255, 255, 244));
            SetRect(panel.rectTransform, new Vector2(0.09f, 0.43f), new Vector2(0.91f, 0.57f), Vector2.zero, Vector2.zero);
            var text = CreateText("Tutorial Text", panel.transform, "카드를 눌러 생활비 몬스터를 정리하세요!", 42, TextAnchor.MiddleCenter, font, new Color32(35, 55, 74, 255));
            SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(34f, 0f), new Vector2(-34f, 0f));
            return root;
        }

        private static GameObject CreateBossWarning(Transform parent, Font font)
        {
            var root = CreateOverlayRoot("Boss Warning", parent, new Color32(255, 83, 77, 58));
            var text = CreateText("Boss Warning Text", root.transform, "월말 청구서 보스 등장!", 56, TextAnchor.MiddleCenter, font, new Color32(255, 70, 72, 255));
            SetRect(text.rectTransform, new Vector2(0f, 0.68f), new Vector2(1f, 0.78f), new Vector2(30f, 0f), new Vector2(-30f, 0f));
            return root;
        }

        private static CardButtonUI[] CreateCardButtons(Transform parent, Font font)
        {
            var result = new CardButtonUI[3];
            var mins = new[] { new Vector2(0.035f, 0.035f), new Vector2(0.355f, 0.035f), new Vector2(0.675f, 0.035f) };
            var sprites = new[]
            {
                ReceiptDungeonArtGenerator.LoadSprite("ui_gold_card"),
                ReceiptDungeonArtGenerator.LoadSprite("ui_green_card"),
                ReceiptDungeonArtGenerator.LoadSprite("ui_purple_card")
            };

            var tray = CreateImage("Card Tray", parent, ReceiptDungeonArtGenerator.LoadSprite("ui_dark_pill"), new Color32(12, 23, 42, 226));
            SetRect(tray.rectTransform, new Vector2(0.02f, 0.015f), new Vector2(0.98f, 0.302f), Vector2.zero, Vector2.zero);

            var energyBack = CreateImage("Energy Back", tray.transform, ReceiptDungeonArtGenerator.LoadSprite("ui_dark_pill"), new Color32(5, 12, 26, 220));
            SetRect(energyBack.rectTransform, new Vector2(0.035f, 0.03f), new Vector2(0.63f, 0.16f), Vector2.zero, Vector2.zero);
            var energyLabel = CreateText("Energy Label", energyBack.transform, "5/10", 40, TextAnchor.MiddleLeft, font, Color.white);
            SetRect(energyLabel.rectTransform, new Vector2(0.035f, 0f), new Vector2(0.19f, 1f), Vector2.zero, Vector2.zero);
            for (var i = 0; i < 10; i++)
            {
                var segment = CreateImage("Energy Segment " + i, energyBack.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), i < 5 ? new Color32(72, 190, 255, 255) : new Color32(20, 35, 54, 255));
                var x = 0.21f + i * 0.073f;
                SetRect(segment.rectTransform, new Vector2(x, 0.25f), new Vector2(x + 0.055f, 0.75f), Vector2.zero, Vector2.zero);
            }

            var drawButton = CreateImage("Draw Button", tray.transform, ReceiptDungeonArtGenerator.LoadSprite("ui_dark_pill"), new Color32(24, 41, 66, 245));
            SetRect(drawButton.rectTransform, new Vector2(0.75f, 0.025f), new Vector2(0.97f, 0.17f), Vector2.zero, Vector2.zero);
            var drawText = CreateText("Draw Label", drawButton.transform, "카드 뽑기", 28, TextAnchor.MiddleCenter, font, Color.white);
            SetRect(drawText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            for (var i = 0; i < 3; i++)
            {
                var obj = CreateImage($"Card Button {i + 1}", parent, sprites[i], Color.white);
                var rect = obj.rectTransform;
                SetRect(rect, mins[i], mins[i] + new Vector2(0.29f, 0.225f), Vector2.zero, Vector2.zero);
                var button = obj.gameObject.AddComponent<Button>();
                button.targetGraphic = obj;

                var icon = CreateImage("Icon", obj.transform, ReceiptDungeonArtGenerator.LoadSprite("icon_point_beam"), Color.white);
                SetRect(icon.rectTransform, new Vector2(0.12f, 0.48f), new Vector2(0.88f, 0.86f), Vector2.zero, Vector2.zero);
                var costBubble = CreateImage("Cost Bubble", obj.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_circle"), new Color32(48, 150, 255, 255));
                SetRect(costBubble.rectTransform, new Vector2(-0.02f, 0.80f), new Vector2(0.19f, 1.02f), Vector2.zero, Vector2.zero);
                var costText = CreateText("Cost", costBubble.transform, (i + 1).ToString(), 39, TextAnchor.MiddleCenter, font, Color.white);
                SetRect(costText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var name = CreateText("Name", obj.transform, "카드", 33, TextAnchor.MiddleCenter, font, new Color32(30, 35, 47, 255));
                SetRect(name.rectTransform, new Vector2(0.06f, 0.34f), new Vector2(0.94f, 0.46f), Vector2.zero, Vector2.zero);
                var desc = CreateText("Description", obj.transform, "효과", 23, TextAnchor.MiddleCenter, font, new Color32(42, 48, 60, 255));
                SetRect(desc.rectTransform, new Vector2(0.09f, 0.12f), new Vector2(0.91f, 0.32f), Vector2.zero, Vector2.zero);
                desc.horizontalOverflow = HorizontalWrapMode.Wrap;
                desc.verticalOverflow = VerticalWrapMode.Truncate;
                var type = CreateText("Type", obj.transform, "공격", 22, TextAnchor.MiddleCenter, font, new Color32(61, 36, 75, 220));
                SetRect(type.rectTransform, new Vector2(0.08f, 0.02f), new Vector2(0.92f, 0.11f), Vector2.zero, Vector2.zero);

                var cooldown = CreateImage("Cooldown Fill", obj.transform, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), new Color32(31, 42, 56, 130));
                cooldown.type = Image.Type.Filled;
                cooldown.fillMethod = Image.FillMethod.Vertical;
                cooldown.fillOrigin = (int)Image.OriginVertical.Bottom;
                SetRect(cooldown.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var cooldownText = CreateText("Cooldown Text", obj.transform, "0", 68, TextAnchor.MiddleCenter, font, Color.white);
                SetRect(cooldownText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

                var cardUi = obj.gameObject.AddComponent<CardButtonUI>();
                cardUi.Configure(button, icon, cooldown, name, desc, cooldownText);
                result[i] = cardUi;
            }

            return result;
        }

        private static (GameObject root, UpgradeChoiceUI[] choices) CreateUpgradeModal(Transform parent, Font font, Sprite panelSprite, Sprite cardSprite, List<UpgradeDefinition> upgrades, UpgradeManager manager)
        {
            var root = CreateOverlayRoot("Upgrade Modal", parent, new Color32(16, 25, 38, 124));
            var panel = CreateImage("Upgrade Panel", root.transform, panelSprite, Color.white);
            SetRect(panel.rectTransform, new Vector2(0.08f, 0.22f), new Vector2(0.92f, 0.75f), Vector2.zero, Vector2.zero);
            var title = CreateText("Upgrade Title", panel.transform, "알뜰 업그레이드 선택!", 50, TextAnchor.MiddleCenter, font, new Color32(35, 55, 74, 255));
            SetRect(title.rectTransform, new Vector2(0f, 0.79f), new Vector2(1f, 0.96f), new Vector2(30f, 0f), new Vector2(-30f, 0f));

            var choices = new UpgradeChoiceUI[3];
            for (var i = 0; i < 3; i++)
            {
                var minY = 0.55f - i * 0.25f;
                var choiceImage = CreateImage($"Upgrade Choice {i + 1}", panel.transform, cardSprite, Color.white);
                SetRect(choiceImage.rectTransform, new Vector2(0.08f, minY), new Vector2(0.92f, minY + 0.19f), Vector2.zero, Vector2.zero);
                var button = choiceImage.gameObject.AddComponent<Button>();
                button.targetGraphic = choiceImage;
                var icon = CreateImage("Icon", choiceImage.transform, upgrades[Mathf.Min(i, upgrades.Count - 1)].iconSprite, Color.white);
                SetRect(icon.rectTransform, new Vector2(0.04f, 0.14f), new Vector2(0.22f, 0.86f), Vector2.zero, Vector2.zero);
                var name = CreateText("Name", choiceImage.transform, "업그레이드", 34, TextAnchor.MiddleLeft, font, new Color32(35, 55, 74, 255));
                SetRect(name.rectTransform, new Vector2(0.25f, 0.5f), new Vector2(0.96f, 0.88f), Vector2.zero, Vector2.zero);
                var desc = CreateText("Description", choiceImage.transform, "효과", 25, TextAnchor.MiddleLeft, font, new Color32(72, 96, 120, 255));
                SetRect(desc.rectTransform, new Vector2(0.25f, 0.13f), new Vector2(0.96f, 0.5f), Vector2.zero, Vector2.zero);
                desc.horizontalOverflow = HorizontalWrapMode.Wrap;

                var choice = choiceImage.gameObject.AddComponent<UpgradeChoiceUI>();
                choice.Configure(button, icon, name, desc);
                choices[i] = choice;
            }

            return (root, choices);
        }

        private static ResultUI CreateResultModal(Transform parent, Font font, Sprite panelSprite, Sprite buttonSprite, GameManager gameManager)
        {
            var root = CreateOverlayRoot("Result Overlay", parent, new Color32(246, 251, 255, 255));
            var panel = CreateImage("Result Panel", root.transform, panelSprite, Color.white);
            SetRect(panel.rectTransform, new Vector2(0.09f, 0.17f), new Vector2(0.91f, 0.84f), Vector2.zero, Vector2.zero);
            var heading = CreateText("Heading", panel.transform, "오늘의 플레이 미션 완료", 48, TextAnchor.MiddleCenter, font, new Color32(35, 55, 74, 255));
            SetRect(heading.rectTransform, new Vector2(0f, 0.84f), new Vector2(1f, 0.95f), new Vector2(28f, 0f), new Vector2(-28f, 0f));
            var scoreLabel = CreateText("Score Label", panel.transform, "SCORE", 28, TextAnchor.MiddleCenter, font, new Color32(86, 104, 122, 255));
            SetRect(scoreLabel.rectTransform, new Vector2(0f, 0.70f), new Vector2(1f, 0.76f), Vector2.zero, Vector2.zero);
            var score = CreateText("Score", panel.transform, "0", 74, TextAnchor.MiddleCenter, font, new Color32(0, 128, 184, 255));
            SetRect(score.rectTransform, new Vector2(0f, 0.59f), new Vector2(1f, 0.71f), Vector2.zero, Vector2.zero);
            var grade = CreateText("Grade", panel.transform, "등급 C", 40, TextAnchor.MiddleCenter, font, new Color32(91, 70, 28, 255));
            SetRect(grade.rectTransform, new Vector2(0f, 0.50f), new Vector2(1f, 0.59f), Vector2.zero, Vector2.zero);
            var title = CreateText("Title", panel.transform, "오늘의 정리왕", 42, TextAnchor.MiddleCenter, font, new Color32(35, 55, 74, 255));
            SetRect(title.rectTransform, new Vector2(0f, 0.41f), new Vector2(1f, 0.50f), Vector2.zero, Vector2.zero);
            var detail = CreateText("Detail", panel.transform, "처치 0 / 최고 콤보 0", 30, TextAnchor.MiddleCenter, font, new Color32(76, 99, 122, 255));
            SetRect(detail.rectTransform, new Vector2(0f, 0.34f), new Vector2(1f, 0.41f), Vector2.zero, Vector2.zero);
            var mission = CreateText("Mission", panel.transform, "포인트 지급 연동 영역", 30, TextAnchor.MiddleCenter, font, new Color32(47, 74, 96, 255));
            SetRect(mission.rectTransform, new Vector2(0.08f, 0.17f), new Vector2(0.92f, 0.33f), Vector2.zero, Vector2.zero);
            mission.horizontalOverflow = HorizontalWrapMode.Wrap;
            mission.verticalOverflow = VerticalWrapMode.Truncate;

            var replay = CreateButton("Replay Button", panel.transform, "다시하기", font, buttonSprite, new Color32(38, 57, 76, 255), 42);
            SetRect(replay.GetComponent<RectTransform>(), new Vector2(0.18f, 0.055f), new Vector2(0.82f, 0.145f), Vector2.zero, Vector2.zero);
            replay.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(replay.onClick, gameManager.BeginRun);

            var result = root.AddComponent<ResultUI>();
            result.Configure(root, score, grade, title, detail, mission, replay);
            return result;
        }

        private static GameObject CreateOverlayRoot(string name, Transform parent, Color color)
        {
            var image = CreateImage(name, parent, ReceiptDungeonArtGenerator.LoadSprite("vfx_square"), color);
            SetRect(image.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return image.gameObject;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var image = obj.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            return image;
        }

        private static Text CreateText(string name, Transform parent, string value, int size, TextAnchor anchor, Font font, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            var text = obj.AddComponent<Text>();
            text.text = value;
            text.font = font;
            text.fontSize = size;
            text.alignment = anchor;
            text.color = color;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Button CreateButton(string name, Transform parent, string label, Font font, Sprite sprite, Color textColor, int fontSize)
        {
            var image = CreateImage(name, parent, sprite, Color.white);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var text = CreateText("Label", image.transform, label, fontSize, TextAnchor.MiddleCenter, font, textColor);
            SetRect(text.rectTransform, Vector2.zero, Vector2.one, new Vector2(18f, 0f), new Vector2(-18f, 0f));
            return button;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            rect.localScale = Vector3.one;
            rect.anchoredPosition3D = Vector3.zero;
        }
    }
}
