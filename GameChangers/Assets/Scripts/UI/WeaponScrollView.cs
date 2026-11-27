using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace UI {
    public class WeaponScrollView : MonoBehaviour {
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private LayoutElement unlockCell;
        [SerializeField] private TMP_Text unlockCostText;
        [SerializeField] private long unlockCost;

        private const string ItemPrefabName = "WeaponScrollItem";
        private readonly List<WeaponScrollItem> items = new List<WeaponScrollItem>();

        private void OnEnable() {
            Refresh();
        }

        private void OnDisable() {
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