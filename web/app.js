const W = 480;
const H = 852;
const TOTAL_TURNS = 5;
const TURN_ENERGY = 4;
const UPGRADE_TURNS = [2, 4];
const CARD_REWARD_TURNS = [1, 3];
const BOSS_TURN = 5;
const STARTING_ENEMIES = 3;
const MAX_BOARD_ENEMIES = 3;
const HERO = { x: 94, y: 532, radius: 34 };
const ENEMY_SLOTS = [
  { x: 108, y: 346 },
  { x: 240, y: 350 },
  { x: 372, y: 346 }
];

const canvas = document.getElementById("game-canvas");
const ctx = canvas.getContext("2d");

const dom = {
  startScreen: document.getElementById("start-screen"),
  hud: document.getElementById("hud"),
  upgradeModal: document.getElementById("upgrade-modal"),
  pauseModal: document.getElementById("pause-modal"),
  resultScreen: document.getElementById("result-screen"),
  startButton: document.getElementById("start-button"),
  quickStartButton: document.getElementById("quick-start-button"),
  pauseButton: document.getElementById("pause-button"),
  resumeButton: document.getElementById("resume-button"),
  restartButton: document.getElementById("restart-button"),
  replayButton: document.getElementById("replay-button"),
  drawButton: document.getElementById("draw-button"),
  timerText: document.getElementById("timer-text"),
  scoreText: document.getElementById("score-text"),
  coinText: document.getElementById("coin-text"),
  menuCoin: document.getElementById("menu-coin"),
  hpFill: document.getElementById("hp-fill"),
  hpText: document.getElementById("hp-text"),
  bossPanel: document.getElementById("boss-panel"),
  bossFill: document.getElementById("boss-fill"),
  selectionPrompt: document.getElementById("selection-prompt"),
  progressFill: document.getElementById("progress-fill"),
  nextUpgradeText: document.getElementById("next-upgrade-text"),
  activeUpgrades: document.getElementById("active-upgrades"),
  cardHand: document.getElementById("card-hand"),
  energyCount: document.getElementById("energy-count"),
  energySegments: document.getElementById("energy-segments"),
  turnActionLabel: document.getElementById("turn-action-label"),
  turnHint: document.getElementById("turn-hint"),
  choiceKicker: document.getElementById("choice-kicker"),
  choiceTitle: document.getElementById("choice-title"),
  upgradeOptions: document.getElementById("upgrade-options"),
  resultGrade: document.getElementById("result-grade"),
  resultScore: document.getElementById("result-score"),
  resultKills: document.getElementById("result-kills"),
  resultTurns: document.getElementById("result-turns"),
  resultHp: document.getElementById("result-hp"),
  resultDetail: document.getElementById("result-detail")
};

const assets = {};
const assetManifest = {
  bg: "./assets/bg_receipts.png",
  chars: "./assets/ai_characters.png",
  cards: "./assets/ai_cards.png"
};

const CARD_THEMES = {
  gold: { bg: "linear-gradient(180deg, #fff29b, #e1a719)", border: "#fff1a2", glow: "rgba(255, 222, 78, 0.62)", role: "#6f4a00" },
  green: { bg: "linear-gradient(180deg, #baff8d, #2fc763)", border: "#b9ff9f", glow: "rgba(110, 255, 113, 0.56)", role: "#0a6b27" },
  purple: { bg: "linear-gradient(180deg, #eba4ff, #8b30d6)", border: "#f0a0ff", glow: "rgba(211, 92, 255, 0.6)", role: "#f4dbff" },
  blue: { bg: "linear-gradient(180deg, #a7dbff, #2a85e9)", border: "#b9e7ff", glow: "rgba(83, 190, 255, 0.56)", role: "#063d85" }
};

const CARDS = [
  { id: "point_beam", name: "적립빔", desc: "가까운 적 처치 시 행동력 +1.", role: "공격", cost: 1, damage: 30, sheet: 0, theme: "blue" },
  { id: "receipt_sweep", name: "영수증 정리", desc: "모든 적에게 피해를 줍니다.", role: "공격", cost: 2, damage: 22, sheet: 1, theme: "green" },
  { id: "coupon_slash", name: "할인 쿠폰", desc: "가장 강한 적에게 큰 피해.", role: "공격", cost: 3, damage: 58, sheet: 2, theme: "purple" },
  { id: "point_bomb", name: "포인트 폭탄", desc: "넓은 범위에 피해를 줍니다.", role: "공격", cost: 3, damage: 44, sheet: 3, theme: "gold" },
  { id: "auto_pay", name: "자동결제", desc: "3번 정산 동안 자동 공격.", role: "공격", cost: 2, damage: 20, sheet: 4, theme: "blue" },
  { id: "one_plus_one", name: "1+1 복제", desc: "직전 카드를 두 번 반복합니다.", role: "지원", cost: 2, damage: 0, sheet: 5, theme: "gold" },
  { id: "cashback_shield", name: "캐시백 실드", desc: "이번 정산 압박을 막습니다.", role: "방어", cost: 2, block: 20, sheet: 4, theme: "green" },
  { id: "budget_freeze", name: "예산 동결", desc: "위험한 적을 1번 동결.", role: "방해", cost: 2, damage: 10, sheet: 2, theme: "purple" }
];

const CARD_REWARD_POOL = [
  "point_beam",
  "receipt_sweep",
  "coupon_slash",
  "point_bomb",
  "auto_pay",
  "one_plus_one",
  "cashback_shield",
  "budget_freeze"
];

const ENEMIES = [
  { id: "coffee", name: "커피 몬스터", hp: 24, speed: 34, score: 95, sprite: 1, size: 78, intent: "attack", pressure: 3 },
  { id: "bag", name: "편의점 봉투", hp: 30, speed: 30, score: 125, sprite: 2, size: 84, intent: "shield", armor: 10 },
  { id: "delivery", name: "배달 박스", hp: 48, speed: 23, score: 190, sprite: 3, size: 88, intent: "attack", pressure: 5 },
  { id: "taxi", name: "택시 미터", hp: 28, speed: 42, score: 150, sprite: 4, size: 76, intent: "rush", pressure: 6 },
  { id: "subscription", name: "구독 유령", hp: 38, speed: 28, score: 175, sprite: 5, size: 84, intent: "shield", armor: 8 },
  { id: "cart", name: "쇼핑 카트", hp: 42, speed: 32, score: 180, sprite: 6, size: 90, intent: "attack", pressure: 5 }
];

const BOSS = { id: "boss", name: "월말 청구서", hp: 220, speed: 10, score: 1600, sprite: 7, size: 146, boss: true, intent: "boss", pressure: 9 };

const UPGRADES = [
  { id: "coffee_stamp", icon: "P", name: "커피 스탬프", desc: "처치 점수 +20%", apply: run => run.scoreMultiplier += 0.2 },
  { id: "one_plus_one", icon: "1+1", name: "편의점 1+1", desc: "카드 효과 15% 확률로 2회 발동", apply: run => run.duplicateChance = Math.min(0.55, run.duplicateChance + 0.15) },
  { id: "delivery_save", icon: "↓", name: "배달비 절약", desc: "받는 압박 -15%", apply: run => run.pressureMultiplier = Math.max(0.58, run.pressureMultiplier * 0.85) },
  { id: "payday", icon: "월", name: "월급날", desc: "모든 카드 피해 +12%", apply: run => run.damageBonus += 0.12 },
  { id: "saver_king", icon: "왕", name: "절약왕", desc: "마감 정산 공격력 +30%", apply: run => run.finalDamageBonus += 0.3 },
  { id: "point_booster", icon: "P", name: "포인트 부스터", desc: "점수 획득 +25%", apply: run => run.scoreMultiplier += 0.25 },
  { id: "auto_settlement", icon: "A", name: "자동정산", desc: "정산 시작마다 가까운 적 자동 공격", apply: run => { run.autoSettlement = true; } },
  { id: "coupon_book", icon: "%", name: "쿠폰북", desc: "할인 쿠폰 피해량 +35%", apply: run => run.couponMultiplier += 0.35 },
  { id: "receipt_master", icon: "↔", name: "영수증 마스터", desc: "영수증 정리 범위 증가", apply: run => run.sweepBonus += 48 },
  { id: "bomb_radius", icon: "◎", name: "포인트 확산", desc: "포인트 폭탄 범위 증가", apply: run => run.bombBonus += 40 },
  { id: "shield_bonus", icon: "🛡", name: "캐시백 보호", desc: "방어 카드 보호 +8", apply: run => run.blockBonus += 8 }
];

let mode = "loading";
let previousMode = "menu";
let lastTime = performance.now();
let menuPulse = 0;
let baseCoins = Number(localStorage.getItem("receiptDungeonCoins") || 12530);
let cardElements = [];
let run = null;

Promise.all(Object.entries(assetManifest).map(([key, src]) => loadImage(key, src))).then(() => {
  buildStaticDom();
  setMode("menu");
  requestAnimationFrame(loop);
});

function loadImage(key, src) {
  return new Promise((resolve, reject) => {
    const image = new Image();
    image.onload = () => { assets[key] = image; resolve(image); };
    image.onerror = reject;
    image.src = src;
  });
}

function buildStaticDom() {
  dom.energySegments.replaceChildren();
  for (let i = 0; i < TURN_ENERGY; i++) {
    const segment = document.createElement("div");
    segment.className = "energy-segment";
    dom.energySegments.append(segment);
  }

  dom.cardHand.replaceChildren();
  cardElements = [0, 1, 2].map(index => {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "card-button";
    button.innerHTML = `
      <div class="card-cost"></div>
      <div class="card-name"></div>
      <div class="card-art"></div>
      <div class="card-description"></div>
      <div class="card-role"></div>
      <div class="cooldown-mask hidden"></div>
    `;
    button.addEventListener("click", () => useHandCard(index));
    dom.cardHand.append(button);
    return button;
  });
  updateCoinText();
}

function loop(now) {
  const dt = Math.min(0.033, (now - lastTime) / 1000 || 0);
  lastTime = now;
  menuPulse += dt;
  try {
    if (mode === "playing" && run) updateRun(dt);
    updateEffects(dt);
    render();
    updateHud();
  } catch (error) {
    console.error("Receipt Dungeon loop error", error);
  }
  requestAnimationFrame(loop);
}

function refreshFrame() {
  try {
    render();
    updateHud();
  } catch (error) {
    console.error("Receipt Dungeon refresh error", error);
  }
}

function startRun() {
  run = {
    elapsed: 0,
    turn: 1,
    turnsUsed: 0,
    totalTurns: TOTAL_TURNS,
    score: 0,
    baseScoreMultiplier: 3,
    scoreMultiplier: 1,
    duplicateChance: 0,
    damageBonus: 0,
    finalDamageBonus: 0,
    couponMultiplier: 1,
    sweepBonus: 0,
    bombBonus: 0,
    pressureMultiplier: 0.82,
    blockBonus: 0,
    autoSettlement: false,
    autoPayCharges: 0,
    hp: 90,
    maxHp: 90,
    block: 0,
    energy: TURN_ENERGY,
    maxEnergy: TURN_ENERGY,
    enemies: [],
    effects: [],
    floating: [],
    deck: shuffle(buildStartingDeck()),
    discard: [],
    hand: [],
    lastNonRepeat: "point_beam",
    milestones: [...UPGRADE_TURNS],
    nextMilestone: 0,
    rewardTurns: [...CARD_REWARD_TURNS],
    nextReward: 0,
    bossSpawned: false,
    bossDefeated: false,
    activeUpgrades: [],
    screenShake: 0,
    endedByHp: false,
    waitingForCard: true,
    kills: 0,
    killsAtTurnStart: 0
  };
  run.hand = drawFreshHand();
  refillBoard(true);
  dom.activeUpgrades.dataset.keys = "";
  setMode("playing");
  refreshFrame();
}

function updateRun(dt) {
  run.elapsed += dt;
  run.screenShake = Math.max(0, run.screenShake - dt * 4);

  for (const enemy of run.enemies) {
    enemy.bob += dt * (2.4 + enemy.speed * 0.02);
    enemy.hit = Math.max(0, enemy.hit - dt * 5);
  }
  run.enemies = run.enemies.filter(enemy => !enemy.dead);
}

function updateEffects(dt) {
  if (!run) return;
  for (const effect of run.effects) effect.age = (effect.age || 0) + dt;
  run.effects = run.effects.filter(effect => effect.age < effect.life);
  for (const text of run.floating) {
    text.age += dt;
    text.y -= dt * 32;
  }
  run.floating = run.floating.filter(text => text.age < text.life);
}

function beginTurn() {
  discardHand();
  run.energy = run.maxEnergy;
  run.block = 0;
  run.killsAtTurnStart = run.kills;
  run.hand = drawFreshHand();
  run.waitingForCard = true;
  refillBoard(false);
  triggerTurnStartEffects();
}

function endTurn() {
  if (mode !== "playing" || !run) return;
  awardSettlementBonus();
  applyEnemyPressure();
  if (run.hp <= 0) {
    run.endedByHp = true;
    finishRun();
    return;
  }

  const completedTurn = run.turn;
  run.turnsUsed = completedTurn;
  if (run.turnsUsed >= run.totalTurns) {
    finishRun();
    return;
  }

  run.turn = completedTurn + 1;
  beginTurn();

  if (run.rewardTurns[run.nextReward] === completedTurn) {
    offerCardReward(completedTurn);
  } else if (run.milestones[run.nextMilestone] === completedTurn) {
    offerUpgrade(completedTurn);
  }
  refreshFrame();
}

function awardSettlementBonus() {
  const killsThisSettlement = Math.max(0, run.kills - run.killsAtTurnStart);
  const unusedEnergy = Math.max(0, Math.floor(run.energy));
  const phaseBonus = 220 + run.turn * 70;
  const cleanupBonus = killsThisSettlement * 240;
  const thriftBonus = unusedEnergy * 45;
  const bonus = Math.round((phaseBonus + cleanupBonus + thriftBonus) * run.scoreMultiplier);
  run.score += bonus;
  addFloating(W * 0.5, 254, `정산 보너스 ${formatNumber(bonus)}`, "#fff171", 0.9);
  if (killsThisSettlement >= 2) addFloating(W * 0.5, 226, "깔끔 정리!", "#8fffd0", 0.82);
}

function applyEnemyPressure() {
  const living = run.enemies.filter(enemy => !enemy.dead);
  let incoming = 0;
  for (const enemy of living) {
    if (enemy.stunned) {
      enemy.stunned = false;
      addFloating(enemy.x, enemy.y - enemy.size * 0.78, "동결 해제", "#a8e9ff", 0.62);
      continue;
    }
    if (enemy.intent === "shield") {
      const armor = enemyIntentArmor(enemy);
      enemy.block = Math.min(40, (enemy.block || 0) + armor);
      addFloating(enemy.x, enemy.y - enemy.size * 0.74, `방어 +${armor}`, "#8fd6ff", 0.58);
      addEffect({ type: "shield", x: enemy.x, y: enemy.y - enemy.size * 0.35, life: 0.42 });
    } else {
      incoming += enemyIntentPower(enemy);
    }
  }
  const blocked = Math.min(run.block, incoming);
  run.block -= blocked;
  const damage = Math.max(0, Math.round((incoming - blocked) * run.pressureMultiplier));
  if (blocked > 0) addFloating(HERO.x + 24, HERO.y - 82, `보호 ${blocked}`, "#95f3ff", 0.68);
  if (damage <= 0) return;
  run.hp = Math.max(0, run.hp - damage);
  addFloating(HERO.x + 26, HERO.y - 78, `압박 -${damage}`, "#ff7870", 0.72);
  addEffect({ type: "impact", x: HERO.x + 26, y: HERO.y - 48, life: 0.28 });
  run.screenShake = Math.max(run.screenShake, 0.14);
}

function triggerTurnStartEffects() {
  if (run.autoSettlement) autoHit("자동정산", 18);
  if (run.autoPayCharges > 0) {
    run.autoPayCharges -= 1;
    autoHit("자동결제", 16);
  }
}

function autoHit(label, amount) {
  const target = nearestEnemy();
  if (!target) return;
  spawnBeam(HERO.x + 30, HERO.y - 50, target.x, target.y - target.size * 0.35);
  damageEnemy(target, amount * phaseDamageMultiplier(), label);
}

function refillBoard(initial) {
  if (!run.bossSpawned && run.turn >= BOSS_TURN) {
    run.bossSpawned = true;
    createEnemy(BOSS, W * 0.5, 362, 1);
    addFloating(W * 0.5, 210, "월말 청구서 마감!", "#ffeb78", 1.15);
    run.screenShake = 0.22;
  }

  if (initial) {
    spawnStarterBoard();
    return;
  }

  const targetCount = boardTargetCount();
  while (run.enemies.filter(enemy => !enemy.dead && !enemy.boss).length < targetCount) spawnEnemy();
}

function boardTargetCount() {
  return Math.min(MAX_BOARD_ENEMIES, STARTING_ENEMIES + Math.floor((run.turn - 1) / 3));
}

function spawnEnemy() {
  const progress = (run.turn - 1) / (TOTAL_TURNS - 1);
  const maxIndex = clamp(Math.floor(lerp(3, ENEMIES.length, progress)), 3, ENEMIES.length);
  const existingIds = new Set(run.enemies.filter(enemy => !enemy.dead && !enemy.boss).map(enemy => enemy.id));
  const candidates = ENEMIES.slice(0, maxIndex);
  const freshCandidates = candidates.filter(enemy => !existingIds.has(enemy.id));
  const definition = choice(freshCandidates.length ? freshCandidates : candidates);
  const occupied = new Set(run.enemies.filter(enemy => !enemy.dead && !enemy.boss).map(enemy => enemy.slot));
  const freeSlots = ENEMY_SLOTS.map((_, index) => index).filter(index => !occupied.has(index));
  const slot = freeSlots.length ? choice(freeSlots) : Math.floor(Math.random() * ENEMY_SLOTS.length);
  const point = ENEMY_SLOTS[slot];
  createEnemy(definition, point.x + random(-8, 8), point.y + random(-4, 8), slot);
}

function spawnStarterBoard() {
  const starterIds = ["coffee", "bag", "delivery"];
  starterIds.forEach((id, slot) => {
    const definition = ENEMIES.find(enemy => enemy.id === id) || ENEMIES[slot];
    const point = ENEMY_SLOTS[slot];
    createEnemy(definition, point.x + random(-5, 5), point.y + random(-3, 5), slot);
  });
}

function createEnemy(definition, x, y, slot = -1) {
  const scale = definition.boss ? 1 : random(0.92, 1.08);
  run.enemies.push({
    ...definition,
    x,
    y,
    slot,
    hp: definition.hp,
    maxHp: definition.hp,
    block: 0,
    stunned: false,
    size: definition.size * scale * (definition.boss ? 1.04 : 1.16),
    bob: random(0, Math.PI * 2),
    hit: 0,
    dead: false
  });
}

function buildStartingDeck() {
  const deck = [
    "point_beam",
    "point_beam",
    "receipt_sweep",
    "receipt_sweep",
    "coupon_slash",
    "point_bomb",
    "cashback_shield",
    "budget_freeze"
  ].map(cardIndexById);
  return deck.length ? deck : CARD_REWARD_POOL.map(cardIndexById);
}

function cardIndexById(id) {
  const index = CARDS.findIndex(card => card.id === id);
  return index >= 0 ? index : 0;
}

function normalizeCardIndex(value) {
  if (Number.isInteger(value) && CARDS[value]) return value;
  if (typeof value === "string") return cardIndexById(value);
  return null;
}

function discardHand() {
  if (!run?.hand?.length) return;
  run.discard.push(...run.hand.filter(index => Number.isInteger(index)));
  run.hand = [];
}

function drawFreshHand() {
  const hand = [];
  while (hand.length < 3) {
    const next = drawOneCard();
    if (!Number.isInteger(next)) break;
    hand.push(next);
  }
  while (hand.length < 3) hand.push(cardIndexById(choice(CARD_REWARD_POOL)));
  return hand;
}

function drawOneCard() {
  if (run.deck.length === 0) {
    if (run.discard.length === 0) return null;
    run.deck = shuffle(run.discard.splice(0));
  }
  return normalizeCardIndex(run.deck.shift());
}

function useHandCard(slot) {
  if (mode !== "playing" || !run) return;
  const cardIndex = run.hand[slot];
  const card = CARDS[cardIndex];
  if (!card) return;
  if (run.energy < card.cost) {
    pulseElement(cardElements[slot]);
    return;
  }
  run.energy -= card.cost;
  run.discard.push(cardIndex);
  run.waitingForCard = false;
  executeCard(card, false);
  replaceHandSlot(slot);
  if (countPlayableCards() <= 0) {
    addFloating(W * 0.74, H - 96, "정산하기", "#bdddff", 0.72);
  }
  refreshFrame();
}

function replaceHandSlot(slot) {
  const nextCard = drawOneCard();
  run.hand[slot] = Number.isInteger(nextCard) ? nextCard : cardIndexById(choice(CARD_REWARD_POOL));
  const element = cardElements[slot];
  if (!element) return;
  element.classList.remove("drawn");
  void element.offsetWidth;
  element.classList.add("drawn");
  setTimeout(() => element.classList.remove("drawn"), 260);
  if (Number.isInteger(nextCard)) {
    const card = CARDS[nextCard];
    addFloating(W * 0.66, H - 116, `${card.name} 드로우`, "#bdddff", 0.58);
  }
}

function executeCard(card, repeated) {
  if (card.id === "one_plus_one") {
    const repeatedCard = CARDS.find(item => item.id === run.lastNonRepeat) || CARDS[0];
    executeCard(repeatedCard, true);
    executeCard(repeatedCard, true);
    addFloating(HERO.x + 85, HERO.y - 126, "1+1!", "#fff171", 0.9);
    return;
  }

  if (!repeated) run.lastNonRepeat = card.id;
  if (card.id === "point_beam") pointBeam(card);
  else if (card.id === "receipt_sweep") receiptSweep(card);
  else if (card.id === "coupon_slash") couponSlash(card);
  else if (card.id === "point_bomb") pointBomb(card);
  else if (card.id === "cashback_shield") cashbackShield(card);
  else if (card.id === "budget_freeze") budgetFreeze(card);
  else if (card.id === "auto_pay") {
    run.autoPayCharges = Math.max(run.autoPayCharges, 3);
    autoHit("자동결제", 16);
    addFloating(HERO.x + 88, HERO.y - 130, "자동결제", "#9bdcff", 0.8);
  }

  if (!repeated && run.duplicateChance > 0 && Math.random() < run.duplicateChance) {
    setTimeout(() => {
      if (mode === "playing" && run) {
        executeCard(card, true);
        addFloating(HERO.x + 92, HERO.y - 126, "추가 발동", "#fff171", 0.85);
      }
    }, 90);
  }
}

function pointBeam(card) {
  const target = nearestEnemy();
  if (!target) {
    addEffect({ type: "spark", x: HERO.x + 46, y: HERO.y - 55, life: 0.35 });
    return;
  }
  spawnBeam(HERO.x + 31, HERO.y - 52, target.x, target.y - target.size * 0.32);
  const killed = damageEnemy(target, card.damage * phaseDamageMultiplier(), card.name);
  if (killed && run.energy < run.maxEnergy) {
    run.energy += 1;
    addFloating(HERO.x + 68, HERO.y - 120, "행동력 +1", "#8eefff", 0.78);
  }
}

function receiptSweep(card) {
  const width = 330 + run.sweepBonus;
  const height = 128;
  const cx = W * 0.58;
  const cy = HERO.y - 106;
  addEffect({ type: "sweep", x: cx, y: cy, width, height, life: 0.32 });
  for (const enemy of run.enemies) {
    if (Math.abs(enemy.x - cx) <= width / 2 && Math.abs(enemy.y - cy) <= height / 2) {
      enemy.x += Math.sign(enemy.x - HERO.x || 1) * 14;
      damageEnemy(enemy, card.damage * phaseDamageMultiplier(), card.name);
    }
  }
}

function couponSlash(card) {
  const target = highestHpEnemy();
  if (!target) return;
  addEffect({ type: "slash", x: target.x, y: target.y - target.size * 0.2, life: 0.34 });
  run.screenShake = Math.max(run.screenShake, 0.1);
  damageEnemy(target, card.damage * run.couponMultiplier * phaseDamageMultiplier(), card.name);
}

function pointBomb(card) {
  const target = clusteredTarget() || nearestEnemy();
  const x = target ? target.x : W * 0.55;
  const y = target ? target.y : HERO.y - 120;
  const radius = 118 + run.bombBonus;
  addEffect({ type: "bomb", x, y, radius, life: 0.5 });
  run.screenShake = Math.max(run.screenShake, 0.16);
  for (const enemy of run.enemies) {
    if (Math.hypot(enemy.x - x, enemy.y - y) <= radius) damageEnemy(enemy, card.damage * phaseDamageMultiplier(), card.name);
  }
}

function cashbackShield(card) {
  const block = (card.block || 0) + run.blockBonus;
  run.block += block;
  addEffect({ type: "shield", x: HERO.x + 18, y: HERO.y - 56, life: 0.55 });
  addFloating(HERO.x + 74, HERO.y - 118, `보호 +${block}`, "#9bf0ff", 0.85);
}

function budgetFreeze(card) {
  const target = mostThreateningEnemy();
  if (!target) return;
  target.stunned = true;
  addEffect({ type: "freeze", x: target.x, y: target.y - target.size * 0.42, radius: target.size * 0.48, life: 0.55 });
  addFloating(target.x, target.y - target.size * 0.85, "예산 동결", "#b9efff", 0.78);
  damageEnemy(target, card.damage * phaseDamageMultiplier(), card.name);
}

function spawnBeam(x1, y1, x2, y2) {
  addEffect({ type: "beam", x1, y1, x2, y2, life: 0.22 });
  addEffect({ type: "spark", x: x2, y: y2, life: 0.36 });
}

function damageEnemy(enemy, amount) {
  if (!enemy || enemy.dead) return false;
  let finalAmount = Math.max(1, Math.round(amount));
  if (enemy.block > 0) {
    const absorbed = Math.min(enemy.block, finalAmount);
    enemy.block -= absorbed;
    finalAmount -= absorbed;
    addFloating(enemy.x, enemy.y - enemy.size * 0.74, `보호 -${absorbed}`, "#8fd6ff", 0.54);
  }
  if (finalAmount <= 0) return false;
  enemy.hp -= finalAmount;
  enemy.hit = 1;
  addFloating(enemy.x, enemy.y - enemy.size * 0.7, formatNumber(finalAmount), "#fff8a8", 0.65);
  if (enemy.hp <= 0) {
    killEnemy(enemy);
    return true;
  }
  return false;
}

function killEnemy(enemy) {
  if (enemy.dead) return;
  enemy.dead = true;
  const gained = Math.round(enemy.score * run.baseScoreMultiplier * run.scoreMultiplier);
  run.score += gained;
  run.kills += 1;
  if (enemy.boss) run.bossDefeated = true;
  addFloating(enemy.x, enemy.y - enemy.size * 0.5, `적립 ${formatNumber(gained)}`, "#ffe660", 0.92);
  if (enemy.boss) addFloating(W * 0.5, 236, "청구서 정산 완료!", "#fff171", 1.05);
  addEffect({ type: "coins", x: enemy.x, y: enemy.y - 20, life: 0.62 });
  run.screenShake = Math.max(run.screenShake, enemy.boss ? 0.28 : 0.06);
}

function offerUpgrade(completedTurn = run.turnsUsed) {
  const available = UPGRADES.filter(upgrade => !run.activeUpgrades.includes(upgrade.id) || upgrade.id === "point_booster" || upgrade.id === "payday");
  const offered = shuffle(available).slice(0, 3);
  dom.choiceKicker.textContent = `${completedTurn}차 정산 보너스`;
  dom.choiceTitle.textContent = "다음 정산 빌드를 고르세요";
  dom.upgradeOptions.replaceChildren();
  for (const upgrade of offered) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "upgrade-option";
    button.innerHTML = `
      <span class="upgrade-icon">${upgrade.icon}</span>
      <span><strong>${upgrade.name}</strong><span>${upgrade.desc}</span></span>
    `;
    button.addEventListener("click", () => chooseUpgrade(upgrade));
    dom.upgradeOptions.append(button);
  }
  setMode("upgrade");
}

function chooseUpgrade(upgrade) {
  upgrade.apply(run);
  run.activeUpgrades.push(upgrade.id);
  run.nextMilestone += 1;
  addFloating(W * 0.5, 286, upgrade.name, "#fff171", 1.0);
  setMode("playing");
  refreshFrame();
}

function offerCardReward(completedTurn) {
  const offered = shuffle(CARD_REWARD_POOL.map(cardIndexById)).slice(0, 3);
  dom.choiceKicker.textContent = `${completedTurn}차 정산 카드 보상`;
  dom.choiceTitle.textContent = "다음부터 섞일 카드 1장을 고르세요";
  dom.upgradeOptions.replaceChildren();
  for (const cardIndex of offered) {
    const card = CARDS[cardIndex];
    const button = document.createElement("button");
    button.type = "button";
    button.className = "upgrade-option card-choice";
    button.style.setProperty("--art-x", `${(card.sheet % 3) * 50}%`);
    button.style.setProperty("--art-y", `${Math.floor(card.sheet / 3) * 100}%`);
    button.innerHTML = `
      <span class="upgrade-icon"></span>
      <span><strong>${card.name}</strong><span>${card.desc}</span></span>
      <span class="card-pill">${roleIcon(card.role)} ${card.cost}</span>
    `;
    button.addEventListener("click", () => chooseCardReward(cardIndex));
    dom.upgradeOptions.append(button);
  }
  setMode("reward");
}

function chooseCardReward(cardIndex) {
  const card = CARDS[cardIndex];
  run.discard.push(cardIndex);
  run.nextReward += 1;
  addFloating(W * 0.5, 286, `${card.name} 획득`, "#fff171", 1.0);
  setMode("playing");
  refreshFrame();
}

function finishRun() {
  const earned = run.endedByHp ? 0 : 0;
  baseCoins += earned;
  localStorage.setItem("receiptDungeonCoins", String(baseCoins));
  dom.resultScore.textContent = formatNumber(run.score);
  dom.resultGrade.textContent = resultGrade(run.score, run.endedByHp);
  dom.resultKills.textContent = `${run.kills}마리`;
  dom.resultTurns.textContent = `${Math.max(run.turnsUsed, run.turn)}/${run.totalTurns}`;
  dom.resultHp.textContent = `${Math.ceil(run.hp)}/${run.maxHp}`;
  dom.resultDetail.textContent = resultDetailText();
  updateCoinText();
  setMode("result");
}

function setMode(next) {
  mode = next;
  dom.startScreen.classList.toggle("hidden", next !== "menu");
  dom.hud.classList.toggle("hidden", next !== "playing" && next !== "upgrade" && next !== "reward" && next !== "paused");
  dom.upgradeModal.classList.toggle("hidden", next !== "upgrade" && next !== "reward");
  dom.pauseModal.classList.toggle("hidden", next !== "paused");
  dom.resultScreen.classList.toggle("hidden", next !== "result");
}

function pauseRun() {
  if (mode !== "playing") return;
  previousMode = "playing";
  setMode("paused");
}

function resumeRun() {
  if (mode !== "paused") return;
  setMode(previousMode);
}

function render() {
  const shake = run ? run.screenShake * 8 : 0;
  ctx.save();
  if (shake > 0) ctx.translate(random(-shake, shake), random(-shake, shake));
  drawBackground();
  if (mode === "menu" || !run) drawMenuScene();
  else drawGameScene();
  ctx.restore();
}

function drawBackground() {
  ctx.drawImage(assets.bg, 0, 0, W, H);
  const gradient = ctx.createLinearGradient(0, 0, 0, H);
  gradient.addColorStop(0, "rgba(5, 14, 35, 0.04)");
  gradient.addColorStop(0.58, "rgba(5, 14, 35, 0.04)");
  gradient.addColorStop(1, "rgba(4, 11, 25, 0.78)");
  ctx.fillStyle = gradient;
  ctx.fillRect(0, 0, W, H);
}

function drawMenuScene() {
  const pulse = Math.sin(menuPulse * 2.2) * 4;
  drawCharacter(1, 86, 501 + pulse * 0.2, 118);
  drawCharacter(2, 170, 557 - pulse * 0.1, 114);
  drawCharacter(0, 253, 511 + pulse, 165);
  drawCharacter(3, 383, 523 - pulse * 0.3, 132, { flip: true });
  drawCharacter(4, 383, 640 + pulse * 0.2, 101, { flip: true });
  drawCharacter(5, 260, 651 - pulse * 0.2, 108);
  drawCoin(376 + pulse * 0.4, 365, 12, 0.85);
  drawCoin(421, 578 + pulse * 0.2, 10, 0.75);
}

function drawGameScene() {
  drawFieldGuides();
  for (const enemy of run.enemies.slice().sort((a, b) => a.y - b.y)) drawEnemy(enemy);
  drawHero();
  for (const effect of run.effects) drawEffect(effect);
  for (const text of run.floating) drawFloatingText(text);
}

function drawFieldGuides() {
  ctx.save();
  ctx.globalAlpha = 0.22;
  ctx.fillStyle = "#07101d";
  ctx.beginPath();
  ctx.ellipse(HERO.x, HERO.y + 9, 84, 22, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.restore();
}

function drawHero() {
  const casting = run.effects.some(effect => effect.type === "beam" && effect.age < effect.life * 0.7);
  if (casting) {
    ctx.save();
    ctx.globalAlpha = 0.38;
    ctx.fillStyle = "#ffe36c";
    ctx.beginPath();
    ctx.arc(HERO.x + 30, HERO.y - 55, 40 + Math.sin(menuPulse * 16) * 5, 0, Math.PI * 2);
    ctx.fill();
    ctx.restore();
  }
  drawCharacter(0, HERO.x, HERO.y, 112);
  drawHeroHpBar();
}

function drawHeroHpBar() {
  const hpRatio = clamp(run.hp / run.maxHp, 0, 1);
  const panelWidth = 108;
  const panelHeight = 24;
  const barWidth = 72;
  const barHeight = 5;
  const y = HERO.y + 9;

  ctx.save();
  ctx.translate(HERO.x, y);
  ctx.fillStyle = "rgba(7, 14, 29, 0.86)";
  roundedRect(ctx, -panelWidth / 2, 0, panelWidth, panelHeight, 10);
  ctx.fill();
  ctx.lineWidth = 1.5;
  ctx.strokeStyle = "rgba(255, 255, 255, 0.18)";
  ctx.stroke();

  ctx.font = "1000 13px ReceiptKR, Malgun Gothic, sans-serif";
  ctx.textAlign = "left";
  ctx.textBaseline = "middle";
  ctx.lineWidth = 3;
  ctx.strokeStyle = "#030712";
  ctx.strokeText("♥", -36, 10);
  ctx.fillStyle = "#ff6a62";
  ctx.fillText("♥", -36, 10);

  ctx.textAlign = "center";
  const hpLabel = run.block > 0 ? `${Math.ceil(run.hp)}/${run.maxHp} +${run.block}` : `${Math.ceil(run.hp)}/${run.maxHp}`;
  ctx.strokeText(hpLabel, 10, 9);
  ctx.fillStyle = "#fff";
  ctx.fillText(hpLabel, 10, 9);

  ctx.translate(-barWidth / 2 + 6, 16);
  roundedRect(ctx, 0, 0, barWidth, barHeight, 3);
  ctx.fillStyle = "rgba(20, 22, 32, 0.94)";
  ctx.fill();
  roundedRect(ctx, 1, 1, (barWidth - 2) * hpRatio, barHeight - 2, 2);
  ctx.fillStyle = hpRatio > 0.35 ? "#67df59" : "#ff6a62";
  ctx.fill();
  ctx.restore();
}

function drawEnemy(enemy) {
  const y = enemy.y + Math.sin(enemy.bob) * 4;
  ctx.save();
  ctx.globalAlpha = 0.28;
  ctx.fillStyle = "#07101d";
  ctx.beginPath();
  ctx.ellipse(enemy.x, enemy.y + enemy.size * 0.3, enemy.size * 0.34, enemy.size * 0.1, 0, 0, Math.PI * 2);
  ctx.fill();
  ctx.restore();
  ctx.save();
  if (enemy.hit > 0) ctx.filter = `brightness(${1 + enemy.hit * 0.8}) saturate(${1 + enemy.hit * 0.5})`;
  drawCharacter(enemy.sprite, enemy.x, y, enemy.size, { flip: enemy.x < HERO.x });
  ctx.restore();
  drawEnemyLabel(enemy, y);
}

function drawEnemyLabel(enemy, y) {
  const intent = enemyIntent(enemy);
  const nameWidth = enemy.boss ? 124 : 92;
  const hpWidth = enemy.boss ? 112 : enemy.block > 0 ? 82 : 68;
  const hpRatio = clamp(enemy.hp / enemy.maxHp, 0, 1);
  const baseY = y + 10;

  ctx.save();
  ctx.translate(enemy.x, baseY);

  ctx.fillStyle = "rgba(6, 12, 24, 0.78)";
  roundedRect(ctx, -nameWidth / 2, 0, nameWidth, 21, 8);
  ctx.fill();
  ctx.lineWidth = 1.5;
  ctx.strokeStyle = "rgba(255, 255, 255, 0.18)";
  ctx.stroke();
  ctx.font = "1000 13px ReceiptKR, Malgun Gothic, sans-serif";
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.lineWidth = 4;
  ctx.strokeStyle = "#030712";
  ctx.strokeText(enemy.name, 0, 10.5);
  ctx.fillStyle = "#fff";
  ctx.fillText(enemy.name, 0, 10.5);

  const hpY = 25;
  ctx.translate(-hpWidth / 2, hpY);
  roundedRect(ctx, 0, 0, hpWidth, 8, 5);
  ctx.fillStyle = "rgba(9, 8, 16, 0.9)";
  ctx.fill();
  ctx.lineWidth = 1.5;
  ctx.strokeStyle = "rgba(255, 255, 255, 0.22)";
  ctx.stroke();
  roundedRect(ctx, 2, 2, (hpWidth - 4) * hpRatio, 4, 3);
  ctx.fillStyle = enemy.boss ? "#ffbf4b" : "#ff5e66";
  ctx.fill();
  ctx.translate(hpWidth / 2, -hpY);

  ctx.font = "900 10px ReceiptKR, Malgun Gothic, sans-serif";
  ctx.lineWidth = 3;
  ctx.strokeStyle = "#030712";
  const hpText = enemy.block > 0 ? `${Math.ceil(enemy.hp)}/${enemy.maxHp}+${enemy.block}` : `${Math.ceil(enemy.hp)}/${enemy.maxHp}`;
  ctx.strokeText(hpText, 0, hpY + 4);
  ctx.fillStyle = "#fff";
  ctx.fillText(hpText, 0, hpY + 4);

  const chipWidth = enemy.boss ? 106 : 92;
  const chipY = 38;
  ctx.fillStyle = "rgba(9, 15, 28, 0.9)";
  roundedRect(ctx, -chipWidth / 2, chipY, chipWidth, 22, 8);
  ctx.fill();
  ctx.strokeStyle = intent.color;
  ctx.lineWidth = 2;
  ctx.stroke();
  ctx.font = "1000 10px ReceiptKR, Malgun Gothic, sans-serif";
  ctx.lineWidth = 3;
  ctx.strokeStyle = "#030712";
  ctx.strokeText(`${intent.icon} ${intent.label}`, 0, chipY + 11);
  ctx.fillStyle = intent.color;
  ctx.fillText(`${intent.icon} ${intent.label}`, 0, chipY + 11);
  ctx.restore();
}

function enemyIntent(enemy) {
  if (enemy.stunned) return { icon: "❄", label: "동결", color: "#aee9ff" };
  if (enemy.intent === "shield") return { icon: "🛡", label: `방어 +${enemyIntentArmor(enemy)}`, color: "#6ec8ff" };
  if (enemy.intent === "rush") return { icon: "»", label: `압박 -${enemyIntentPower(enemy)}`, color: "#ffcf44" };
  if (enemy.intent === "boss") return { icon: "!", label: `청구 -${enemyIntentPower(enemy)}`, color: "#ffdf62" };
  return { icon: "⚔", label: `압박 -${enemyIntentPower(enemy)}`, color: "#ff8c4d" };
}

function drawEffect(effect) {
  const t = (effect.age || 0) / effect.life;
  ctx.save();
  if (effect.type === "beam") {
    ctx.globalAlpha = 1 - t;
    ctx.lineCap = "round";
    ctx.strokeStyle = "#fffad0";
    ctx.lineWidth = 11 * (1 - t) + 3;
    ctx.beginPath();
    ctx.moveTo(effect.x1, effect.y1);
    ctx.lineTo(effect.x2, effect.y2);
    ctx.stroke();
    ctx.strokeStyle = "#ffd124";
    ctx.lineWidth = 4;
    ctx.stroke();
  } else if (effect.type === "spark") {
    ctx.globalAlpha = 1 - t;
    for (let i = 0; i < 10; i++) {
      const angle = (Math.PI * 2 * i) / 10 + t * 2;
      const r = 10 + t * 38;
      ctx.fillStyle = i % 2 ? "#fffbd0" : "#ffc928";
      ctx.beginPath();
      ctx.arc(effect.x + Math.cos(angle) * r, effect.y + Math.sin(angle) * r, 2.5 * (1 - t), 0, Math.PI * 2);
      ctx.fill();
    }
  } else if (effect.type === "sweep") {
    ctx.globalAlpha = 0.85 * (1 - t);
    ctx.fillStyle = "#c6ff8f";
    ctx.translate(effect.x, effect.y);
    ctx.rotate(-0.08);
    roundedRect(ctx, -effect.width / 2, -effect.height / 2, effect.width, effect.height, 28);
    ctx.fill();
    ctx.strokeStyle = "#fffbd0";
    ctx.lineWidth = 6;
    ctx.stroke();
  } else if (effect.type === "slash") {
    ctx.globalAlpha = 1 - t;
    ctx.translate(effect.x, effect.y);
    ctx.rotate(-0.58);
    ctx.strokeStyle = "#fae5ff";
    ctx.lineWidth = 18 * (1 - t) + 4;
    ctx.lineCap = "round";
    ctx.beginPath();
    ctx.moveTo(-54, 0);
    ctx.quadraticCurveTo(0, -30, 58, 0);
    ctx.stroke();
    ctx.strokeStyle = "#b52bff";
    ctx.lineWidth = 7;
    ctx.stroke();
  } else if (effect.type === "bomb") {
    const r = effect.radius * easeOut(t);
    ctx.globalAlpha = 1 - t;
    const gradient = ctx.createRadialGradient(effect.x, effect.y, r * 0.12, effect.x, effect.y, r);
    gradient.addColorStop(0, "rgba(255, 249, 182, 0.95)");
    gradient.addColorStop(0.35, "rgba(255, 201, 36, 0.65)");
    gradient.addColorStop(1, "rgba(255, 141, 32, 0)");
    ctx.fillStyle = gradient;
    ctx.beginPath();
    ctx.arc(effect.x, effect.y, r, 0, Math.PI * 2);
    ctx.fill();
  } else if (effect.type === "coins") {
    ctx.globalAlpha = 1 - t;
    for (let i = 0; i < 7; i++) {
      const angle = -Math.PI / 2 + (i - 3) * 0.26;
      drawCoin(effect.x + Math.cos(angle) * t * 68, effect.y + Math.sin(angle) * t * 68, 7, 1 - t * 0.2);
    }
  } else if (effect.type === "impact") {
    ctx.globalAlpha = 1 - t;
    ctx.strokeStyle = "#ff746c";
    ctx.lineWidth = 5;
    ctx.beginPath();
    ctx.arc(effect.x, effect.y, 14 + t * 28, 0, Math.PI * 2);
    ctx.stroke();
  } else if (effect.type === "shield") {
    ctx.globalAlpha = 0.78 * (1 - t);
    ctx.strokeStyle = "#9cf2ff";
    ctx.fillStyle = "rgba(84, 192, 255, 0.14)";
    ctx.lineWidth = 5;
    ctx.beginPath();
    ctx.arc(effect.x, effect.y, 28 + t * 24, 0, Math.PI * 2);
    ctx.fill();
    ctx.stroke();
  } else if (effect.type === "freeze") {
    ctx.globalAlpha = 0.88 * (1 - t);
    ctx.strokeStyle = "#bdf3ff";
    ctx.lineWidth = 4;
    for (let i = 0; i < 6; i++) {
      const angle = (Math.PI * 2 * i) / 6;
      ctx.beginPath();
      ctx.moveTo(effect.x, effect.y);
      ctx.lineTo(effect.x + Math.cos(angle) * effect.radius * (0.65 + t * 0.45), effect.y + Math.sin(angle) * effect.radius * (0.65 + t * 0.45));
      ctx.stroke();
    }
  }
  ctx.restore();
}

function drawFloatingText(text) {
  const t = text.age / text.life;
  ctx.save();
  ctx.globalAlpha = 1 - t;
  drawOutlinedText(text.text, text.x, text.y, Math.round(22 * text.scale), text.color);
  ctx.restore();
}

function drawCharacter(index, x, y, size, options = {}) {
  const cols = 4;
  const rows = 2;
  const sw = assets.chars.width / cols;
  const sh = assets.chars.height / rows;
  const sx = (index % cols) * sw;
  const sy = Math.floor(index / cols) * sh;
  const ratio = sw / sh;
  const dw = size * ratio;
  const dh = size;
  ctx.save();
  ctx.translate(x, y);
  if (options.flip) ctx.scale(-1, 1);
  ctx.drawImage(assets.chars, sx, sy, sw, sh, -dw / 2, -dh, dw, dh);
  ctx.restore();
}

function drawCoin(x, y, radius = 9, alpha = 1) {
  ctx.save();
  ctx.globalAlpha *= alpha;
  const gradient = ctx.createRadialGradient(x - radius * 0.3, y - radius * 0.4, radius * 0.2, x, y, radius);
  gradient.addColorStop(0, "#fff4a4");
  gradient.addColorStop(0.52, "#ffd23f");
  gradient.addColorStop(1, "#c97710");
  ctx.fillStyle = gradient;
  ctx.beginPath();
  ctx.arc(x, y, radius, 0, Math.PI * 2);
  ctx.fill();
  ctx.lineWidth = Math.max(2, radius * 0.18);
  ctx.strokeStyle = "#ffe98b";
  ctx.stroke();
  ctx.fillStyle = "#8e5600";
  ctx.font = `900 ${Math.max(8, radius * 1.15)}px ReceiptKR`;
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillText("P", x, y + 0.5);
  ctx.restore();
}

function updateHud() {
  updateCoinText();
  if (!run) return;
  dom.timerText.textContent = `${run.turn}/${run.totalTurns}`;
  dom.scoreText.textContent = formatNumber(run.score);
  dom.hpFill.style.width = `${(run.hp / run.maxHp) * 100}%`;
  dom.hpText.textContent = `${Math.ceil(run.hp)}/${run.maxHp}`;
  dom.selectionPrompt.classList.toggle("prompt-hidden", mode !== "playing" || !run.waitingForCard);
  dom.progressFill.style.width = `${(run.turnsUsed / run.totalTurns) * 100}%`;
  dom.energyCount.textContent = String(Math.floor(run.energy));
  dom.energyCount.nextElementSibling.textContent = `/${run.maxEnergy}`;
  const playableCount = countPlayableCards();
  dom.turnActionLabel.textContent = "정산하기";
  dom.drawButton.classList.toggle("refill-ready", playableCount === 0);
  dom.turnHint.textContent = turnHintText(playableCount);
  [...dom.energySegments.children].forEach((segment, index) => {
    segment.classList.toggle("on", index < Math.floor(run.energy));
    segment.style.display = index < run.maxEnergy ? "block" : "none";
  });
  const next = run.milestones[run.nextMilestone];
  dom.nextUpgradeText.textContent = next ? `${next}차` : run.bossSpawned ? "마감" : "청구서";
  const boss = run.enemies.find(enemy => enemy.boss);
  dom.bossPanel.classList.toggle("hidden", !boss);
  if (boss) {
    dom.bossPanel.querySelector(".boss-label").textContent = "월말 청구서";
    dom.bossFill.style.width = `${clamp(boss.hp / boss.maxHp, 0, 1) * 100}%`;
  }
  renderActiveUpgrades();
  renderCards();
}

function countPlayableCards() {
  if (!run || mode !== "playing") return 0;
  return run.hand.reduce((count, cardIndex, slot) => {
    const card = CARDS[cardIndex];
    return count + (card && run.energy >= card.cost ? 1 : 0);
  }, 0);
}

function turnHintText(playableCount) {
  if (mode === "upgrade") return "보너스를 고르면 다음 정산 카드가 리필됩니다.";
  if (mode === "reward") return "새 카드는 버린 카드 더미에 들어가 다음 순환부터 등장합니다.";
  if (mode !== "playing") return "카드 설명을 보고 전략적으로 선택하세요!";
  if (run.waitingForCard) return "카드를 쓰면 같은 자리에 새 카드가 드로우됩니다.";
  if (playableCount === 0) return "행동력이 부족합니다. 정산하기로 이번 영수증을 마감하세요.";
  return "더 뽑힌 카드까지 보고 정산 타이밍을 잡으세요.";
}

function renderCards() {
  run.hand.forEach((index, slot) => {
    const card = CARDS[index];
    const element = cardElements[slot];
    if (!card) {
      element.disabled = true;
      element.classList.remove("ready");
      element.querySelector(".card-cost").textContent = "-";
      element.querySelector(".card-name").textContent = "카드 없음";
      element.querySelector(".card-description").textContent = "정산 후 새 카드가 들어옵니다.";
      element.querySelector(".card-role").textContent = "";
      element.querySelector(".cooldown-mask").classList.add("hidden");
      return;
    }
    const theme = CARD_THEMES[card.theme];
    const ready = mode === "playing" && run.energy >= card.cost;
    element.style.setProperty("--card-bg", theme.bg);
    element.style.setProperty("--card-border", theme.border);
    element.style.setProperty("--card-glow", theme.glow);
    element.style.setProperty("--card-role", theme.role);
    element.style.setProperty("--art-x", `${(card.sheet % 3) * 50}%`);
    element.style.setProperty("--art-y", `${Math.floor(card.sheet / 3) * 100}%`);
    element.classList.toggle("ready", ready);
    element.disabled = mode !== "playing" || run.energy < card.cost;
    element.querySelector(".card-cost").textContent = card.cost;
    element.querySelector(".card-name").textContent = card.name;
    element.querySelector(".card-description").textContent = card.desc;
    element.querySelector(".card-role").textContent = `${roleIcon(card.role)} ${card.role}`;
    const cooldown = element.querySelector(".cooldown-mask");
    cooldown.classList.add("hidden");
    cooldown.textContent = "";
  });
}

function renderActiveUpgrades() {
  const keys = run.activeUpgrades.join(",");
  if (dom.activeUpgrades.dataset.keys === keys) return;
  dom.activeUpgrades.dataset.keys = keys;
  dom.activeUpgrades.replaceChildren();
  const recent = run.activeUpgrades.slice(-3);
  const items = recent.length ? recent.map(id => UPGRADES.find(upgrade => upgrade.id === id)) : [
    { icon: "P", name: "커피 스탬프" },
    { icon: "1+1", name: "편의점 1+1" },
    { icon: "↓", name: "배달비 절약" }
  ];
  for (const item of items) {
    const chip = document.createElement("div");
    chip.className = "upgrade-chip";
    chip.innerHTML = `<span>${item.icon}</span><small>${item.name}</small>`;
    dom.activeUpgrades.append(chip);
  }
}

function nearestEnemy() {
  let best = null;
  let bestDistance = Infinity;
  for (const enemy of run.enemies) {
    const distance = Math.hypot(enemy.x - HERO.x, enemy.y - HERO.y);
    if (distance < bestDistance) {
      bestDistance = distance;
      best = enemy;
    }
  }
  return best;
}

function highestHpEnemy() {
  return run.enemies.reduce((best, enemy) => (best && best.hp > enemy.hp ? best : enemy), null);
}

function clusteredTarget() {
  let best = null;
  let bestCount = 0;
  for (const enemy of run.enemies) {
    let count = 0;
    for (const other of run.enemies) if (Math.hypot(enemy.x - other.x, enemy.y - other.y) < 120) count += 1;
    if (count > bestCount) {
      bestCount = count;
      best = enemy;
    }
  }
  return best;
}

function mostThreateningEnemy() {
  let best = null;
  let bestThreat = -Infinity;
  for (const enemy of run.enemies) {
    if (enemy.dead || enemy.stunned) continue;
    const threat = enemy.intent === "shield" ? enemyIntentArmor(enemy) * 0.65 : enemyIntentPower(enemy) + enemy.hp * 0.02;
    if (threat > bestThreat) {
      best = enemy;
      bestThreat = threat;
    }
  }
  return best || highestHpEnemy();
}

function enemyIntentPower(enemy) {
  const turnScale = 1 + Math.max(0, run.turn - 1) * 0.035;
  const bossScale = enemy.boss ? 1 + Math.max(0, run.turn - BOSS_TURN) * 0.08 : 1;
  return Math.max(1, Math.round((enemy.pressure || 4) * turnScale * bossScale));
}

function enemyIntentArmor(enemy) {
  const turnScale = 1 + Math.max(0, run.turn - 1) * 0.04;
  return Math.max(1, Math.round((enemy.armor || 8) * turnScale));
}

function phaseDamageMultiplier() {
  return (1 + run.damageBonus) * (run.turn >= BOSS_TURN ? 1 + run.finalDamageBonus : 1);
}

function resultGrade(score, endedByHp) {
  if (endedByHp) return "다시 정산 도전";
  if (run?.bossDefeated) return "월말 청구서 정산왕";
  if (score >= 9000) return "오늘의 정리왕";
  if (score >= 6000) return "영수증 수호자";
  if (score >= 3000) return "알뜰 루키";
  return "소비 정리 시작";
}

function resultDetailText() {
  if (run.endedByHp) return `총 ${run.kills}마리 정산. 생활비 압박이 커져 다시 준비해야 합니다.`;
  if (run.bossDefeated) return `월말 청구서까지 정산 완료. 5번 정산 미션을 깔끔하게 끝냈습니다.`;
  return `총 ${run.kills}마리 정산. 미션 완료, 청구서는 일부 남았습니다.`;
}

function roleIcon(role) {
  if (role === "방어") return "🛡";
  if (role === "방해") return "❄";
  if (role === "지원") return "↻";
  return "⚔";
}

function addEffect(effect) {
  if (!run) return;
  run.effects.push({ age: 0, ...effect });
}

function addFloating(x, y, text, color, scale = 1) {
  if (!run) return;
  run.floating.push({ x, y, text, color, scale, age: 0, life: 0.78 + scale * 0.16 });
}

function updateCoinText() {
  const text = formatNumber(baseCoins);
  dom.menuCoin.textContent = text;
  dom.coinText.textContent = text;
}

function drawOutlinedText(text, x, y, size, fill) {
  ctx.save();
  ctx.font = `1000 ${size}px ReceiptKR, Malgun Gothic, sans-serif`;
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.lineJoin = "round";
  ctx.lineWidth = Math.max(3, size * 0.22);
  ctx.strokeStyle = "#050914";
  ctx.strokeText(text, x, y);
  ctx.fillStyle = fill;
  ctx.fillText(text, x, y);
  ctx.restore();
}

function roundedRect(context, x, y, width, height, radius) {
  const r = Math.min(radius, width / 2, height / 2);
  context.beginPath();
  context.moveTo(x + r, y);
  context.arcTo(x + width, y, x + width, y + height, r);
  context.arcTo(x + width, y + height, x, y + height, r);
  context.arcTo(x, y + height, x, y, r);
  context.arcTo(x, y, x + width, y, r);
  context.closePath();
}

function formatNumber(value) {
  return Math.max(0, Math.round(value)).toLocaleString("ko-KR");
}

function choice(items) {
  return items[Math.floor(Math.random() * items.length)];
}

function shuffle(items) {
  for (let i = items.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [items[i], items[j]] = [items[j], items[i]];
  }
  return items;
}

function lerp(a, b, t) {
  return a + (b - a) * clamp(t, 0, 1);
}

function clamp(value, min, max) {
  return Math.max(min, Math.min(max, value));
}

function random(min, max) {
  return min + Math.random() * (max - min);
}

function easeOut(t) {
  return 1 - Math.pow(1 - t, 3);
}

function pulseElement(element) {
  if (!element) return;
  element.classList.remove("shake");
  void element.offsetWidth;
  element.classList.add("shake");
}

dom.startButton.addEventListener("click", startRun);
dom.quickStartButton.addEventListener("click", startRun);
dom.drawButton.addEventListener("click", endTurn);
dom.pauseButton.addEventListener("click", pauseRun);
dom.resumeButton.addEventListener("click", resumeRun);
dom.restartButton.addEventListener("click", startRun);
dom.replayButton.addEventListener("click", startRun);

document.addEventListener("keydown", event => {
  if (event.key === "1") useHandCard(0);
  if (event.key === "2") useHandCard(1);
  if (event.key === "3") useHandCard(2);
  if (event.key.toLowerCase() === "e") endTurn();
  if (event.key === "Escape") {
    if (mode === "playing") pauseRun();
    else if (mode === "paused") resumeRun();
  }
});
