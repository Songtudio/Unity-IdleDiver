using UnityEngine;

namespace UI {
    /// <summary>
    /// 이 RectTransform을 <see cref="Screen.safeArea"/>에 맞춰 앵커로 고정함. (노치, 펀치홀 등 Android 컷아웃 대응)
    /// 자식 UI는 이 오브젝트 아래에 두면 Safe Area 안에 배치됨.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour {
        private RectTransform rectTransform;
        private Rect appliedArea;

        private void OnEnable() {
            Apply();
        }

        private void OnRectTransformDimensionsChange() {
            Apply();
        }

        private void Apply() {
            int screenWidth = Screen.width;
            int screenHeight = Screen.height;
            var safeArea = Screen.safeArea;
            if (screenWidth <= 0 || screenHeight <= 0 || safeArea == appliedArea) return;

            if (rectTransform == null) {
                rectTransform = (RectTransform)transform;
            }

            appliedArea = safeArea;
            var anchorMin = safeArea.position;
            var anchorMax = safeArea.position + safeArea.size;
            anchorMin.x /= screenWidth;
            anchorMin.y /= screenHeight;
            anchorMax.x /= screenWidth;
            anchorMax.y /= screenHeight;

            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
