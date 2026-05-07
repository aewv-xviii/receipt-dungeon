using System;
using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class UpgradeChoiceUI : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private Text nameText;
        [SerializeField] private Text descriptionText;

        public void Configure(Button uiButton, Image icon, Text upgradeName, Text description)
        {
            button = uiButton;
            iconImage = icon;
            nameText = upgradeName;
            descriptionText = description;
        }

        public void Bind(UpgradeDefinition upgrade, Action<UpgradeDefinition> onSelected)
        {
            if (iconImage != null) iconImage.sprite = upgrade.iconSprite;
            if (nameText != null) nameText.text = upgrade.koreanName;
            if (descriptionText != null) descriptionText.text = upgrade.description;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onSelected?.Invoke(upgrade));
        }
    }
}
