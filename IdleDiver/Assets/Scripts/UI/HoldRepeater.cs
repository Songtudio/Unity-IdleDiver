using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI {
    /// <summary>버튼을 일정 시간 이상 누르고 있으면 일정 간격으로 OnRepeat를 호출함.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class HoldRepeater : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
        [SerializeField] private float holdDelay = .5f;
        [SerializeField] private float repeatInterval = .1f;

        public event Action OnRepeat;

        /// <summary>이번 누름에서 반복 호출이 한 번이라도 일어났는지 여부. 이 경우 뒤따르는 클릭은 무시해야 함.</summary>
        public bool HasRepeated { get; private set; }

        private Button button;
        private CancellationTokenSource cts;

        private void Awake() {
            button = GetComponent<Button>();
        }

        public void OnPointerDown(PointerEventData eventData) {
            HasRepeated = false;
            StopRepeat();
            cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            RepeatAsync(eventData, cts.Token).Forget();
        }

        public void OnPointerUp(PointerEventData eventData) {
            StopRepeat();
        }

        public void OnPointerExit(PointerEventData eventData) {
            StopRepeat();
        }

        private void OnDisable() {
            StopRepeat();
        }

        private void StopRepeat() {
            if (cts == null) return;

            cts.Cancel();
            cts.Dispose();
            cts = null;
        }

        private async UniTask RepeatAsync(PointerEventData pointer, CancellationToken token) {
            bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(holdDelay), true, PlayerLoopTiming.Update, token).SuppressCancellationThrow();
            if (isCanceled) return;

            while (CanRepeat(pointer)) {
                HasRepeated = true;
                OnRepeat?.Invoke();

                isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(repeatInterval), true, PlayerLoopTiming.Update, token).SuppressCancellationThrow();
                if (isCanceled) return;
            }
        }

        // 버튼이 비활성화되었거나 스크롤을 위해 드래그 중이면 반복을 멈춤.
        private bool CanRepeat(PointerEventData pointer) {
            if (!button.IsInteractable() || pointer.dragging) return false;

            float threshold = EventSystem.current != null ? EventSystem.current.pixelDragThreshold : 10f;
            return (pointer.position - pointer.pressPosition).sqrMagnitude <= threshold * threshold;
        }
    }
}
