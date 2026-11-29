using UnityEngine;

public class MovementFacing : MonoBehaviour {
    [SerializeField] private Transform visualPivot;
    [SerializeField] private float forwardAngle;

    private Vector3 previousPosition;
    private bool firstFrame;
    private bool facingLeft;

    private void OnEnable() {
        firstFrame = true;
        facingLeft = false;
        visualPivot.localRotation = Quaternion.identity;
        var scale = visualPivot.localScale;
        scale.x = Mathf.Abs(scale.x);
        visualPivot.localScale = scale;
    }

    private void LateUpdate() {
        Vector2 direction = transform.position - previousPosition;
        previousPosition = transform.position;

        if (firstFrame) {
            firstFrame = false;
            return;
        }
        if (direction.sqrMagnitude < .000001f) return;

        if (Mathf.Abs(direction.x) > .0001f) {
            facingLeft = direction.x < 0f;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        float spriteAngle = facingLeft ? 180f - forwardAngle : forwardAngle;
        visualPivot.localRotation = Quaternion.Euler(0f, 0f, angle - spriteAngle);

        var scale = visualPivot.localScale;
        scale.x = facingLeft ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
        visualPivot.localScale = scale;
    }
}