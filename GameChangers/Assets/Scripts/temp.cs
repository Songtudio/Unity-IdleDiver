
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyFSM : MonoBehaviour
{
    public enum State
    {
        Search,
        Attack,
        VisitPoint
    }

    [Header("State")]
    [SerializeField] private State currentState = State.Search;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 40f;
    [SerializeField] private float arriveDistance = 0.15f;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Combat")]
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private float searchRange = 8f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;

    private Rigidbody2D rb;
    private Collider2D target;
    private Vector2 desiredVelocity;

    private int patrolIndex;
    private float nextAttackTime;
    private float nextSearchTime;

    private Vector2 visitPoint;
    private Vector2 returnPoint;
    private bool isReturning;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentState = State.Search;
    }

    private void Update()
    {
        switch (currentState)
        {
            case State.Search:
                UpdateSearch();
                break;

            case State.Attack:
                UpdateAttack();
                break;

            case State.VisitPoint:
                UpdateVisitPoint();
                break;
        }
    }

    private void FixedUpdate()
    {
        Vector2 force =
            (desiredVelocity - rb.linearVelocity)
            * rb.mass / Time.fixedDeltaTime;

        force = Vector2.ClampMagnitude(
            force, acceleration * rb.mass);

        rb.AddForce(force, ForceMode2D.Force);
    }

    // =========================
    // State Transition
    // =========================

    private void ChangeState(State nextState)
    {
        if (currentState == nextState)
            return;

        ExitState(currentState);
        currentState = nextState;
        EnterState(nextState);
    }

    private void EnterState(State state)
    {
        switch (state)
        {
            case State.Attack:
                desiredVelocity = Vector2.zero;
                break;

            case State.VisitPoint:
                isReturning = false;
                break;
        }
    }

    private void ExitState(State state)
    {
        desiredVelocity = Vector2.zero;
    }

    // =========================
    // Search State
    // =========================

    private void UpdateSearch()
    {
        if (target != null &&
            DistanceToTarget() > searchRange)
        {
            target = null;
        }

        if (target == null && Time.time >= nextSearchTime)
        {
            target = FindTarget();
            nextSearchTime = Time.time + 0.2f;
        }

        if (target != null)
        {
            if (DistanceToTarget() <= attackRange)
            {
                ChangeState(State.Attack);
                return;
            }

            MoveTo(target.ClosestPoint(rb.position));
            return;
        }

        Patrol();
    }

    // =========================
    // Attack State
    // =========================

    private void UpdateAttack()
    {
        if (target == null ||
            DistanceToTarget() > attackRange)
        {
            ChangeState(State.Search);
            return;
        }

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            // target.GetComponentInParent<IDamageable>() ?.TakeDamage(10f);
        }
    }

    // =========================
    // VisitPoint State
    // =========================

    public void Visit(Vector2 destination)
    {
        returnPoint = rb.position;
        visitPoint = destination;
        isReturning = false;

        ChangeState(State.VisitPoint);
    }

    private void UpdateVisitPoint()
    {
        Vector2 destination = isReturning
            ? returnPoint
            : visitPoint;

        if (Vector2.Distance(rb.position, destination)
            <= arriveDistance)
        {
            if (isReturning)
                ChangeState(State.Search);
            else
                isReturning = true;

            desiredVelocity = Vector2.zero;
            return;
        }

        MoveTo(destination);
    }

    // =========================
    // Common Methods
    // =========================

    private void MoveTo(Vector2 destination)
    {
        desiredVelocity =
            (destination - rb.position).normalized
            * moveSpeed;
    }

    private float DistanceToTarget()
    {
        return Vector2.Distance(
            rb.position,
            target.ClosestPoint(rb.position));
    }

    private Collider2D FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            rb.position, searchRange, targetLayer);

        Collider2D closest = null;
        float minDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (hit.attachedRigidbody == rb)
                continue;

            float distance = Vector2.Distance(
                rb.position,
                hit.ClosestPoint(rb.position));

            if (distance < minDistance)
            {
                closest = hit;
                minDistance = distance;
            }
        }

        return closest;
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            desiredVelocity = Vector2.zero;
            return;
        }

        Vector2 destination =
            patrolPoints[patrolIndex].position;

        if (Vector2.Distance(rb.position, destination)
            <= arriveDistance)
        {
            patrolIndex =
                (patrolIndex + 1) % patrolPoints.Length;
        }

        MoveTo(patrolPoints[patrolIndex].position);
    }
}
