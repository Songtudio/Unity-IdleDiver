using Fish;
using UnityEngine;

public abstract class FishBase : MonoBehaviour {
    private const float SlowdownDistance = 1f;
    private const float ArrivalDistance = 0.02f;

    public int Reward { get; private set; }
    protected float MoveSpeed { get; private set; }
    protected float MoveRadius { get; private set; }

    public abstract FishData.Info GetBaseStats(FishData data);

    protected Vector3 SpawnPosition { get; set; }
    protected Vector3 targetPosition = Vector3.back;

    public int Health { get; private set; }
    public CircleCollider2D HitCollider { get; private set; }
    public bool IsMovementPaused { get; set; }
    private double stunnedUntil;
    private double pulledUntil;
    private Vector2 pullCenter;
    private float pullSpeed;

    private void Awake() {
        HitCollider = GetComponentInChildren<CircleCollider2D>();
    }

    private void Update() {
        double now = Time.timeAsDouble;
        if (now < stunnedUntil) return;
        if (now < pulledUntil) {
            var position = transform.position;
            var destination = new Vector3(pullCenter.x, pullCenter.y, position.z);
            transform.position = Vector3.MoveTowards(position, destination, pullSpeed * Time.deltaTime);
            return;
        }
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

    public void Stun(float duration) {
        stunnedUntil = System.Math.Max(stunnedUntil, Time.timeAsDouble + duration);
    }

    public void PullTowards(Vector2 center, float speed, double until) {
        pullCenter = center;
        pullSpeed = speed;
        pulledUntil = until;
    }

    public void Initialize(Vector3 localPosition, int health, int reward, float moveSpeed, float moveRadius) {
        Health = health;
        Reward = reward;
        MoveSpeed = moveSpeed;
        MoveRadius = moveRadius;
        IsMovementPaused = false;
        stunnedUntil = 0;
        pulledUntil = 0;
        transform.localPosition = localPosition;
        SpawnPosition = localPosition;
        targetPosition = Vector3.back;
    }
}