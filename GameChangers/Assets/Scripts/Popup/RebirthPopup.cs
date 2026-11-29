using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Map;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace Popup {
    public sealed class RebirthPopup : PopupHandler {
        [SerializeField] private TMP_Text pearlText;
        [SerializeField] private TMP_Text rewardText;
        [SerializeField] private GameObject notice;
        [SerializeField] private ScrollRect upgradeScroll;

        private readonly List<RebirthUpgradeItem> items = new List<RebirthUpgradeItem>();
        private CountTextTweener pearlCounter;
        private StageManager stage;
        private bool isRebirthing;
        private bool forceRebirth;

        public override void SetData(Param param, int sortingOrder) {
            base.SetData(param, sortingOrder);
            forceRebirth = GameManager.Instance.CurrentStageManager.IsAllCleared;
            for (int i = 0; i < (int)RebirthUpgrade.Count; i++) {
                var item = ObjectPooling.Instance.Get<RebirthUpgradeItem>(nameof(RebirthUpgradeItem), upgradeScroll.content);
                if (item == null) continue;

                item.Bind((RebirthUpgrade)i, Upgrade);
                items.Add(item);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(upgradeScroll.content);
            upgradeScroll.verticalNormalizedPosition = 1f;
            Refresh();
        }

        private void OnEnable() {
            stage = GameManager.Instance.CurrentStageManager;
            stage.OnCleared += OnStageCleared;
        }

        private void OnDisable() {
            if (stage != null) {
                stage.OnCleared -= OnStageCleared;
            }

            var pool = ObjectPooling.Instance;
            foreach (var item in items) {
                if (pool != null && item != null && item.gameObject.activeSelf) {
                    pool.TryAbandon(nameof(RebirthUpgradeItem), item.gameObject);
                }
            }
            items.Clear();
            pearlCounter?.Kill();
        }

        protected override void OnClickOk() {
            if (isRebirthing || RebirthManager.Instance.PendingReward == 0) return;

            isRebirthing = true;
            RebirthAsync().Forget();
        }

        private async UniTask RebirthAsync() {
            Refresh();
            try {
                await RebirthManager.Instance.TryRebirthAsync();
            } finally {
                isRebirthing = false;
                if (this != null && isActiveAndEnabled) {
                    Refresh();
                }
            }
        }

        private void Upgrade(RebirthUpgrade type) {
            if (!isRebirthing && RebirthManager.Instance.TryUpgrade(type)) {
                Refresh();
            }
        }

        private void OnStageCleared(int stageNumber) {
            Refresh();
        }

        private void Refresh() {
            int reward = RebirthManager.Instance.PendingReward;

            pearlCounter ??= new CountTextTweener(pearlText, FormatPearls);
            pearlCounter.Set(RebirthManager.Instance.Pearls);
            int requiredStage = Array.FindIndex(RebirthManager.Instance.Data.stageRewards, static pearls => pearls > 0) + 1;
            rewardText.text = reward > 0 ? $"Earn {FormatPearls(reward)}" : $"Clear Stage {requiredStage} to rebirth";
            okButton.gameObject.SetActive(reward > 0);
            okButton.interactable = !isRebirthing;

            // 올클리어 상태에서 열린 팝업에 안내를 표시하고 닫기 버튼을 숨김.
            bool showForcedNotice = forceRebirth && GameManager.Instance.CurrentStageManager.IsAllCleared;
            notice.SetActive(showForcedNotice);
            quitButton.gameObject.SetActive(!showForcedNotice);
            quitButton.interactable = !isRebirthing;

            foreach (var item in items) {
                item.Refresh(!isRebirthing);
            }
        }

        private static string FormatPearls(long amount) => $"{amount:N0} {(amount == 1 ? "Pearl" : "Pearls")}";
    }
}