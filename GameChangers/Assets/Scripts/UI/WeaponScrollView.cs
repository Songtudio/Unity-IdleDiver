using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Popup;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace UI {
    public class WeaponScrollView : MonoBehaviour {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private LayoutElement unlockCell;
        [SerializeField] private Button unlockButton;
        [SerializeField] private TMP_Text unlockCostText;

        private const string ItemPrefabName = "WeaponScrollItem";
        private readonly List<WeaponScrollItem> items = new List<WeaponScrollItem>();
        private bool isClickUnlocked;
        private int viewRevision;

        private void OnEnable() {
            unlockButton.onClick.AddListener(OnClickUnlock);
            SaveManager.Instance.CoinsChanged += RefreshUnlockCost;
            SaveManager.Instance.RunReset += Refresh;
            Refresh();
        }

        private void OnDisable() {
            viewRevision++;
            unlockButton.onClick.RemoveListener(OnClickUnlock);
            SaveManager.Instance.CoinsChanged -= RefreshUnlockCost;
            SaveManager.Instance.RunReset -= Refresh;
            ReleaseItems();
        }

        public void Refresh() {
            ReleaseItems();

            var oxygen = ObjectPooling.Instance.Get<WeaponScrollItem>(ItemPrefabName, scrollRect.content);
            if (oxygen != null) {
                items.Add(oxygen);
                oxygen.InitializeOxygenTank();
            }

            foreach (var weapon in WeaponManager.Instance.Equipments) {
                var item = ObjectPooling.Instance.Get<WeaponScrollItem>(ItemPrefabName, scrollRect.content);
                if (item != null) {
                    items.Add(item);
                    item.InitializeWeapon(weapon);
                }
            }

            if (items.Count > 0) {
                var itemLayout = items[0].GetComponent<LayoutElement>();
                unlockCell.minHeight = itemLayout.minHeight;
                unlockCell.preferredHeight = itemLayout.preferredHeight;
                unlockCell.flexibleHeight = itemLayout.flexibleHeight;
            }
            unlockCell.transform.SetAsLastSibling();
            RefreshUnlockCost();

            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }

        private void OnClickUnlock() {
            if (isClickUnlocked 
                || !WeaponManager.Instance.CanUnlock 
                || SaveManager.Instance.Coins < WeaponManager.Instance.UnlockCost) return;

            isClickUnlocked = true;
            UnlockAsync().Forget();
        }

        private async UniTask UnlockAsync() {
            int revision = viewRevision;
            var save = SaveManager.Instance.SaveData;
            try {
                RefreshUnlockCost();
                var result = await PopupManager.Instance.ShowAsync(nameof(ChoicePopup));
                if (result == null || this == null || !isActiveAndEnabled || revision != viewRevision ||
                    save != SaveManager.Instance.SaveData) return;

                if (result is not ChoicePopup.Result { weapon: not null } choice) {
                    Debug.LogError("WeaponScrollView.UnlockAsync::invalid result of ChoicePopup");
                    return;
                }

                var weaponManager = WeaponManager.Instance;
                long beforeCost = weaponManager.UnlockCost;
                if (!weaponManager.CanUnlock || SaveManager.Instance.Coins < beforeCost ||
                    weaponManager.HasWeapon(choice.weapon.Type)) return;

                choice.weapon.Initialize(1, weaponManager.Equipments.Count);
                weaponManager.AddWeapon(choice.weapon);
                SaveManager.Instance.Coins -= beforeCost;
                Refresh();
            } finally {
                isClickUnlocked = false;
                if (this != null && isActiveAndEnabled) {
                    RefreshUnlockCost();
                }
            }
        }


        private void RefreshUnlockCost() {
            var weaponManager = WeaponManager.Instance;

            unlockCostText.text = weaponManager.CanUnlock ? $"Cost {weaponManager.UnlockCost:N0}" : "Max";
            unlockButton.interactable = weaponManager.CanUnlock && !isClickUnlocked && SaveManager.Instance.Coins >= weaponManager.UnlockCost;
        }

        private void ReleaseItems() {
            var pool = ObjectPooling.Instance;
            foreach (var item in items) {
                if (pool != null && item != null && item.gameObject.activeSelf) {
                    pool.TryAbandon(ItemPrefabName, item.gameObject);
                }
            }
            items.Clear();
        }
    }
}