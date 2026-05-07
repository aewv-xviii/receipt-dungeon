# Receipt Dungeon / 오늘의 영수증 던전

Unity 2D prototype for a mobile-first, short-session reward mini-game pitch demo.

The browser demo is a compressed card roguelite loop: play visible cards from a small deck, immediately draw a replacement card into the used slot, read enemy intents, press settlement to resolve pressure/defense and pop a settlement bonus, take card rewards after settlements 1/3, choose upgrades after settlements 2/4, fight the monthly bill boss on settlement 5, and end on a mission-complete result screen.

## Project

- Unity: `2022.3.62f3`
- Project path: `C:\dev\receipt-dungeon`
- Main scene: `Assets/_ReceiptDungeon/Scenes/Main.unity`
- Current verified build: WebGL
- WebGL status: WebGL Build Support is installed and `Builds/WebGL` builds successfully.
- Embedded UI font: `Assets/_ReceiptDungeon/Fonts/NotoSansKR-VF.ttf`

## How To Run

Browser prototype:

1. Run `node server.mjs` from `C:\dev\receipt-dungeon`.
2. Open `http://0.0.0.0:8212/` or `http://127.0.0.1:8212/`.
3. The server maps `/`, `/app.js`, `/styles.css`, and `/assets/*` to the H5 prototype under `web/`, so `/web/index.html` is no longer required.
4. If the folder is served by a generic static server instead of `server.mjs`, the root `index.html` embeds `web/index.html` so the game still opens from `/`.
5. The H5 start screen uses `web/assets/start_reference.png` as the current pitch-reference key art, with a `5번 정산` rule label and the real `게임 시작` hit area overlaid on the large yellow button.

Unity prototype:

1. Open this folder in Unity Hub or run Unity directly:
   `D:\03_Development\Unity Hub\Editor\2022.3.62f3\Editor\Unity.exe`
2. Open `Assets/_ReceiptDungeon/Scenes/Main.unity`.
3. Press Play.
4. Click `1판 하고 미션 완료`.
5. Use the three card buttons at the bottom with mouse or touch.

## Editor Tools

Use these Unity menu items to regenerate the demo:

- `Tools/Receipt Dungeon/Generate Procedural Art`
- `Tools/Receipt Dungeon/Import AI Art Sheets`
- `Tools/Receipt Dungeon/Build Demo Scene`
- `Tools/Receipt Dungeon/Run Validation`
- `Tools/Receipt Dungeon/Build Windows Demo`
- `Tools/Receipt Dungeon/Build WebGL Demo`

The scene builder recreates procedural PNG sprites, imports AI PNG art if present, creates ScriptableObject card/enemy/upgrade data, the UI, the gameplay scene, and build settings.

## AI Art Pipeline

AI-generated art lives under:

`Assets/_ReceiptDungeon/Art/AI`

Current expected files:

- `bg_receipts.png`: portrait gameplay background.
- `ai_characters.png`: 4x2 transparent sprite sheet.
- `ai_cards.png`: 3x2 transparent card-art sheet.

The raw generated files are kept under:

`Assets/_ReceiptDungeon/Art/AI/Source`

The character sheet order is:

1. hero
2. coffee monster
3. convenience-store bag
4. delivery box
5. taxi meter
6. subscription ghost
7. shopping cart
8. monthly bill boss

The card sheet order is:

1. point beam
2. receipt sweep
3. coupon slash
4. point bomb
5. auto pay
6. one plus one

Run `Tools/Receipt Dungeon/Import AI Art Sheets` after replacing either sheet. Run `Tools/Receipt Dungeon/Build Demo Scene` to reconnect the scene. If the AI files are missing, the project falls back to procedural art.

## Gameplay Content

Cards:

- `적립빔`: nearest enemy beam attack
- `영수증 정리`: horizontal sweep damage
- `할인 쿠폰`: heavy damage against the highest-health enemy
- `포인트 폭탄`: area explosion
- `자동결제`: short automatic beam sequence
- `1+1 복제`: repeats the last non-repeat card twice
- `캐시백 실드`: adds block against this settlement's pressure
- `예산 동결`: stuns the most threatening enemy intent for one settlement

Enemies:

- coffee monster: pressure attack
- convenience-store bag: defense intent
- delivery box: heavy pressure attack
- taxi meter: fast pressure intent
- subscription ghost: defense intent
- shopping cart: pressure attack
- monthly bill boss: final bill pressure

Upgrades include score multiplier, duplicate chance, pressure reduction, damage bonus, final-phase damage, auto-settlement, coupon damage, receipt sweep size, bomb radius, and stronger block cards.

## Reward Policy

The client does not award real points.

The result screen intentionally uses generic copy:

- `오늘의 플레이 미션 완료`
- `포인트 지급 연동 영역`
- `실제 포인트 지급은 서버 정책에 따라 처리됩니다.`

`GameManager.ReportMissionComplete()` is only a stub for server-side mission validation. Score is only for grade, replay motivation, and sharing-style presentation.

Avoid adding score-based point payouts, random point boxes, roulette, slot, jackpot, gacha, betting, or rank-based cash rewards.

## Build Notes

WebGL build output:

`Builds/WebGL/index.html`

Verified via batch build:

```powershell
& "D:\03_Development\Unity Hub\Editor\2022.3.62f3\Editor\Unity.exe" `
  -batchmode -nographics -quit `
  -projectPath "C:\dev\receipt-dungeon" `
  -executeMethod ReceiptDungeon.Editor.ReceiptDungeonBuild.BuildWebGlDemo
```

Local HTTP smoke check:

```powershell
cd C:\dev\receipt-dungeon\Builds\WebGL
python -m http.server 8123 --bind 127.0.0.1
```

Then open `http://127.0.0.1:8123/index.html`.

Latest generated WebGL payload size: about `34.2 MB` uncompressed with Unity compression disabled for simple local serving.

Windows build output:

`Builds/Windows/ReceiptDungeon.exe`

Verified via batch build:

```powershell
& "D:\03_Development\Unity Hub\Editor\2022.3.62f3\Editor\Unity.exe" `
  -batchmode -nographics -quit `
  -projectPath "C:\dev\receipt-dungeon" `
  -executeMethod ReceiptDungeon.Editor.ReceiptDungeonBuild.BuildWindowsDemo
```

Automated smoke run:

```powershell
& "C:\dev\receipt-dungeon\Builds\Windows\ReceiptDungeon.exe" `
  -batchmode -receiptDungeonSmoke `
  -logFile "C:\dev\receipt-dungeon\Logs\player-smoke-graphics.log"
```

The smoke mode accelerates the short run, auto-uses cards, auto-selects upgrades, and exits after reaching the result screen.

Pitch screenshot capture:

```powershell
& "C:\dev\receipt-dungeon\Builds\Windows\ReceiptDungeon.exe" `
  -batchmode -receiptDungeonCapture `
  -captureDir "C:\dev\receipt-dungeon\Screenshots" `
  -logFile "C:\dev\receipt-dungeon\Logs\pitch-capture.log"
```

Generated screenshots:

- `Screenshots/01_start.png`
- `Screenshots/02_gameplay.png`
- `Screenshots/03_upgrade.png`
- `Screenshots/04_result.png`

Production risk: this prototype is made in Unity for fast visual/gameplay validation. For KakaoPay-style in-app deployment, test early inside the actual target mobile WebView. If Unity WebGL size or performance is unacceptable, port the same design to Phaser, PixiJS, or another lightweight H5 engine.

## Known Limitations

- AI-generated art is now wired in for the main background, character sheet, and card art sheet. It is still pitch-demo art, not final production illustration.
- No audio clips are included yet; scripts are structured for visual juice first.
- No backend mission validation exists; reward integration is intentionally stubbed.
- Batch validation checks scene/data/build presence; the Windows player smoke run covers the accelerated short-session loop to the result screen.
- Windows Standalone rebuild can be flaky immediately after WebGL target switching on this machine; WebGL is the current primary build target.

## Production TODO

- Test the Windows build interactively and record four pitch screens: start, gameplay, upgrade, result.
- Test touch behavior inside the target mobile browser/WebView.
- Iterate on AI art sheets or replace them with production sprites if the pitch direction is accepted.
- Add lightweight audio feedback and mute handling.
- Implement server-owned mission completion validation and anti-abuse checks.
