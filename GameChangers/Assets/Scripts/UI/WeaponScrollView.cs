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
        [SerializeField] private long unlockCost;

        private const string ItemPrefabName = "WeaponScrollItem";
        private readonly List<WeaponScrollItem> items = new List<WeaponScrollItem>();
        private bool isClickUnlocked = false;

        private void OnEnable() {
            unlockButton.onClick.AddListener(OnClickUnlock);
            Refresh();
        }

        private void OnDisable() {
            unlockButton.onClick.RemoveListener(OnClickUnlock);
            ReleaseItems();
        }

        public void Refresh() {
            ReleaseItems();

            foreach (var weapon in WeaponManager.Instance.Equipments) {
                var item = ObjectPooling.Instance.Get<WeaponScrollItem>(ItemPrefabName, scrollRect.content);
                if (item == null) continue;

                item.Initialize(weapon);
                item.transform.SetAsLastSibling();
                items.Add(item);
            }

            if (items.Count > 0) {
                var itemLayout = items[0].GetComponent<LayoutElement>();
                unlockCell.minHeight = itemLayout.minHeight;
                unlockCell.preferredHeight = itemLayout.preferredHeight;
                unlockCell.flexibleHeight = itemLayout.flexibleHeight;
            }
            unlockCell.transform.SetAsLastSibling();
            SetUnlockCost(unlockCost);

            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
            
            if (WeaponManager.Instance.Equipments.Count == (int)WeaponManager.WeaponType.Count) {
                unlockButton.interactable = false;
                unlockCostText.text = "Max";
            }
        }

        private void OnClickUnlock() {
            if (isClickUnlocked) return;

            isClickUnlocked = true;
            UnlockAsync().Forget();
        }

        private async UniTask UnlockAsync() {
            var result = await PopupManager.Instance.ShowAsync(nameof(ChoicePopup));

            if (result is ChoicePopup.Result choice) {
                WeaponManager.Instance.AddWeapon(choice.weapon);
                Refresh();
            } else {
                Debug.LogError("WeaponScrollView.UnlockAsync::invalid result of Choicepoup");
            }
            isClickUnlocked = false;
        }

        public void SetUnlockCost(long cost) {
            unlockCost = cost;
            unlockCostText.text = $"Cost {unlockCost:N0}";
        }

        private void ReleaseItems() {
            var pool = ObjectPooling.Instance;
            foreach (var item in items) {
                if (item == null) continue;

                item.Release();
                if (pool != null) pool.TryAbandon(ItemPrefabName, item.gameObject);
            }
            items.Clear();
        }
    }
}