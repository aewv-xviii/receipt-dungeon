using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class CardButtonUI : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private Image cooldownFill;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text cooldownText;

        private Coroutine pulseRoutine;

        public void Configure(Button uiButton, Image icon, Image cooldown, Text cardName, Text description, Text cooldownLabel)
        {
            button = uiButton;
            iconImage = icon;
            cooldownFill = cooldown;
            nameText = cardName;
            descriptionText = description;
            cooldownText = cooldownLabel;
        }

        public void SetClickHandler(Action onClick)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick?.Invoke());
        }

        public void Refresh(CardRuntime runtime, bool inputEnabled)
        {
            if (runtime == null || runtime.Definition == null)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            var definition = runtime.Definition;
            if (iconImage != null) iconImage.sprite = definition.iconSprite;
            if (nameText != null) nameText.text = definition.koreanName;
            if (descriptionText != null) descriptionText.text = definition.description;

            var ready = runtime.IsReady && inputEnabled;
            if (button != null) button.interactable = ready;

            if (cooldownFill != null)
            {
                cooldownFill.gameObject.SetActive(!runtime.IsReady);
                cooldownFill.fillAmount = definition.cooldown <= 0f ? 0f : Mathf.Clamp01(runtime.CooldownRemaining / definition.cooldown);
            }

            if (cooldownText != null)
            {
                cooldownText.gameObject.SetActive(!runtime.IsReady);
                cooldownText.text = Mathf.CeilToInt(runtime.CooldownRemaining).ToString();
            }
        }

        public void Pulse()
        {
            if (pulseRoutine != null)
            {
                StopCoroutine(pulseRoutine);
            }

            pulseRoutine = StartCoroutine(PulseRoutine());
        }

        private IEnumerator PulseRoutine()
        {
            transform.localScale = Vector3.one * 1.08f;
            var elapsed = 0f;
            while (elapsed < 0.18f)
            {
                elapsed += Time.unscaledDeltaTime;
                transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, Time.unscaledDeltaTime * 14f);
                yield return null;
            }

            transform.localScale = Vector3.one;
        }
    }
}
