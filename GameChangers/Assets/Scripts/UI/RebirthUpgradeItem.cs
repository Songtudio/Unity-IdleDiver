using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace UI {
    public sealed class RebirthUpgradeItem : MonoBehaviour {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text detailsText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private Button upgradeButton;

        private RebirthUpgrade type;
        private Action<RebirthUpgrade> OnUpgrade;

        internal void Bind(RebirthUpgrade type, Action<RebirthUpgrade> onUpgrade) {
            this.type = type;
            OnUpgrade = onUpgrade;
            transform.localScale = Vector3.one;

            var info = RebirthManager.Instance.Data.GetUpgrade(type);
            icon.sprite = SpriteCacheHelper.Get(info.spriteName);
            nameText.text = info.displayName;
            detailsText.text = FormatDetails(info);
            upgradeButton.onClick.AddListener(OnClickUpgrade);
        }

        internal void Refresh(bool canInteract) {
            int cost = RebirthManager.Instance.GetUpgradeCost(type);

            levelText.text = $"Lv. {RebirthManager.Instance.GetLevel(type)} / {RebirthManager.Instance.MaxLevel}";
            costText.text = cost > 0 ? $"Upgrade\n{cost:N0} Pearls" : "Max";
            upgradeButton.interactable = canInteract && cost > 0 && RebirthManager.Instance.Pearls >= cost;
        }

        private void OnDisable() {
            icon.sprite = null;
            upgradeButton.onClick.RemoveListener(OnClickUpgrade);
            OnUpgrade = null;
        }

        private void OnClickUpgrade() {
            OnUpgrade?.Invoke(type);
        }

        private static string FormatDetails(RebirthData.Info info) {
            var details = new StringBuilder();

            if (info.oxygenPerLevel > 0) {
                AppendEffect($"+{info.oxygenPerLevel:0%} max oxygen");
            }
            if (info.moveSpeedPerLevel > 0) {
                AppendEffect($"+{info.moveSpeedPerLevel:0%} swim speed");
            }
            if (info.rangePerLevel > 0) {
                AppendEffect($"+{info.rangePerLevel:0%} range");
            }
            if (info.radiusPerLevel > 0) {
                AppendEffect($"+{info.radiusPerLevel:0%} radius");
            }
            if (info.cooldownReductionPerLevel > 0) {
                AppendEffect($"-{info.cooldownReductionPerLevel:0%} cooldown");
            }
            if (info.piercePerLevel > 0) {
                AppendEffect($"+{info.piercePerLevel} pierce");
            }
            return details.ToString();

            void AppendEffect(string effect) {
                if (details.Length > 0) {
                    details.Append(" / ");
                }
                details.Append(effect);
            }
        }
    }
}