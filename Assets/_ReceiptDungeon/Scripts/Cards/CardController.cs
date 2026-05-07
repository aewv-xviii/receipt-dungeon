using System.Collections.Generic;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class CardController : MonoBehaviour
    {
        [SerializeField] private List<CardDefinition> deck = new List<CardDefinition>();
        [SerializeField] private CardButtonUI[] cardButtons = new CardButtonUI[3];
        [SerializeField] private CardEffects cardEffects;

        private readonly List<CardRuntime> runtimes = new List<CardRuntime>();
        private readonly CardRuntime[] hand = new CardRuntime[3];
        private CardDefinition lastNonRepeatCard;

        public float CooldownMultiplier { get; private set; } = 1f;
        public float DuplicateChance { get; private set; }

        public void Configure(List<CardDefinition> definitions, CardButtonUI[] buttons, CardEffects effects)
        {
            deck = definitions;
            cardButtons = buttons;
            cardEffects = effects;
        }

        private void Update()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            var inputEnabled = GameManager.Instance.IsCombatRunning;
            for (var i = 0; i < runtimes.Count; i++)
            {
                runtimes[i].Tick(Time.deltaTime);
            }

            RefreshButtons(inputEnabled);
        }

        public void ResetCards()
        {
            runtimes.Clear();
            for (var i = 0; i < deck.Count; i++)
            {
                runtimes.Add(new CardRuntime(deck[i]));
            }

            CooldownMultiplier = 1f;
            DuplicateChance = 0f;
            lastNonRepeatCard = null;

            for (var i = 0; i < hand.Length; i++)
            {
                hand[i] = runtimes[Mathf.Min(i, runtimes.Count - 1)];
                var index = i;
                cardButtons[i].SetClickHandler(() => TryUseCard(index));
            }

            RefreshButtons(false);
        }

        public void TryUseCard(int slot)
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsCombatRunning || slot < 0 || slot >= hand.Length)
            {
                return;
            }

            var runtime = hand[slot];
            if (runtime == null || !runtime.IsReady)
            {
                return;
            }

            cardButtons[slot].Pulse();
            var definition = runtime.Definition;

            if (definition.effectType == CardEffectType.OnePlusOne)
            {
                var repeated = lastNonRepeatCard != null ? lastNonRepeatCard : FindFirstNonRepeatCard();
                cardEffects.Execute(repeated);
                cardEffects.Execute(repeated);
            }
            else
            {
                cardEffects.Execute(definition);
                lastNonRepeatCard = definition;
                if (DuplicateChance > 0f && Random.value < DuplicateChance)
                {
                    cardEffects.Execute(definition);
                    GameManager.Instance.Effects.SpawnFloatingText(Vector3.up * 2.2f, "1+1!", new Color(1f, 0.95f, 0.35f, 1f));
                }
            }

            runtime.StartCooldown(CooldownMultiplier);
            DrawReplacement(slot, definition);
            RefreshButtons(true);
        }

        public void AddDuplicateChance(float amount)
        {
            DuplicateChance = Mathf.Clamp01(DuplicateChance + amount);
        }

        public void ReduceCooldown(float amount)
        {
            CooldownMultiplier = Mathf.Clamp(CooldownMultiplier * (1f - amount), 0.45f, 1f);
        }

        private void DrawReplacement(int slot, CardDefinition previous)
        {
            if (runtimes.Count <= hand.Length)
            {
                return;
            }

            for (var attempt = 0; attempt < 12; attempt++)
            {
                var candidate = runtimes[Random.Range(0, runtimes.Count)];
                if (candidate.Definition == previous || IsInHand(candidate))
                {
                    continue;
                }

                hand[slot] = candidate;
                return;
            }
        }

        private bool IsInHand(CardRuntime runtime)
        {
            for (var i = 0; i < hand.Length; i++)
            {
                if (hand[i] == runtime)
                {
                    return true;
                }
            }

            return false;
        }

        private CardDefinition FindFirstNonRepeatCard()
        {
            for (var i = 0; i < deck.Count; i++)
            {
                if (deck[i].effectType != CardEffectType.OnePlusOne)
                {
                    return deck[i];
                }
            }

            return null;
        }

        private void RefreshButtons(bool inputEnabled)
        {
            for (var i = 0; i < cardButtons.Length; i++)
            {
                if (cardButtons[i] != null)
                {
                    cardButtons[i].Refresh(hand[i], inputEnabled);
                }
            }
        }
    }
}
