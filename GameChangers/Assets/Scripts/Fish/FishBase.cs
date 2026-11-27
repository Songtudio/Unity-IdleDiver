using UnityEngine;

public abstract class FishBase : MonoBehaviour {
    private const float SlowdownDistance = 1f;
    private const float ArrivalDistance = 0.02f;

    public int Reward { get; private set; }
    protected float MoveSpeed => 2f;
    protected float MoveRadius => 10f;

    protected Vector3 SpawnPosition { get; set; }
    protected Vector3 targetPosition = Vector3.back;

    public int Health { get; private set; }
    public bool IsMovementPaused { get; set; }

    private void Update() {
        if (IsMovementPaused) return;

        if (targetPosition == Vector3.back) {
            Vector2 offset = Random.insideUnitCircle * MoveRadius;
            targetPosition = SpawnPosition + (Vector3)offset;
            return;
        }

        float distance = Vector3.Distance(transform.localPosition, targetPosition);
        if (distance <= ArrivalDistance) {
            transform.localPosition = targetPosition;
            targetPosition = Vector3.back;
            return;
        }

        // 도착할 때쯤 느리게
        float t = MoveSpeed * Time.deltaTime / Mathf.Max(distance, SlowdownDistance);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, t);
    }
    
    public void TakeDamage(int damage) {
        Health = Mathf.Max(0, Health - damage);
    }

    public void Initialize(Vector3 localPosition, int health, int reward) {
        Health = health;
        Reward = reward;
        IsMovementPaused = false;
        transform.localPosition = localPosition;
        SpawnPosition = localPosition;
        targetPosition = Vector3.back;
    }
}