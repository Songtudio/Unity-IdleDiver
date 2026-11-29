using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lofelt.NiceVibrations;
using Song.Haptic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Common {
    /// <summary>
    /// 방치형 게임에 맞게 진동이 계속 울리지 않도록, 게임 시작 또는 유저 터치 후 <see cref="ActiveSec"/> 동안만
    /// <see cref="HapticHelper.PlayPreset"/>을 호출하는 Wrapper.
    /// 터치는 앱 전체에서 감지하며, 활성화된 Button을 터치한 경우 Selection을 재생함.
    /// </summary>
    public static class TimedHapticHelper {
        public const float ActiveSec = 120f;

        private static readonly List<RaycastResult> RaycastResults = new List<RaycastResult>();

        private static float activeUntil;

        public static bool IsActive => Time.realtimeSinceStartup < activeUntil;

        public static void PlayPreset(HapticPatterns.PresetType type) {
            if (!IsActive) return;

            HapticHelper.PlayPreset(type);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartWatching() {
            Refresh();
            WatchPressAsync(Application.exitCancellationToken).Forget();
        }

        private static void Refresh() {
            activeUntil = Time.realtimeSinceStartup + ActiveSec;
        }

        private static async UniTask WatchPressAsync(CancellationToken token) {
            while (!token.IsCancellationRequested) {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                CheckPress();
            }
        }

        private static void CheckPress() {
            var touchscreen = Touchscreen.current;
            if (touchscreen != null) {
                var touches = touchscreen.touches;
                for (int i = 0; i < touches.Count; i++) {
                    var touch = touches[i];
                    if (touch.press.wasPressedThisFrame) {
                        OnPressed(touch.position.ReadValue());
                    }
                }
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame) {
                OnPressed(mouse.position.ReadValue());
            }
        }

        private static void OnPressed(Vector2 position) {
            Refresh();

            if (IsOverButton(position)) {
                PlayPreset(HapticPatterns.PresetType.LightImpact);
            }
        }

        private static bool IsOverButton(Vector2 position) {
            var eventSystem = EventSystem.current;
            if (eventSystem == null) return false;

            var pointerData = new PointerEventData(eventSystem) { position = position };
            eventSystem.RaycastAll(pointerData, RaycastResults);
            if (RaycastResults.Count == 0) return false;

            // 가장 위에 있는 UI가 활성화된 Button(의 자식)인 경우만 해당함.
            var button = RaycastResults[0].gameObject.GetComponentInParent<Button>();
            return button != null && button.IsInteractable();
        }
    }
}
