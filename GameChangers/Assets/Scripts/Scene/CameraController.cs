using UnityEngine;

namespace Scene {
    public class CameraController : MonoBehaviour {
        [SerializeField] private Transform target;

        private const float CameraYOffset = 6f;

        private void LateUpdate() {
            Vector3 position = target.position;
            position.z = transform.position.z;
            position.y -= CameraYOffset;
            transform.position = position;
        }
    }
}