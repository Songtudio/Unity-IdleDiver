using UnityEngine;

namespace Scene {
    public class CameraController : MonoBehaviour {
        [SerializeField] private Transform target;

        private void LateUpdate() {
            Vector3 position = target.position;
            position.z = transform.position.z;
            transform.position = position;
        }
    }
}