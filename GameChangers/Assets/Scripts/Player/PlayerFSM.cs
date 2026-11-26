using System;
using Map;
using Player;
using UnityEngine;

public class PlayerFSM : MonoBehaviour {
    public enum State {
        Move,
        Attack,
        Breathe
    }

    public static event Action BreatheCompleted;

    private StageManager stageManager;
    private FishBase targetFish;
    private Transform oxygenTank;
    private float breatheTime;
    private float oxygenAtArrival;
    private float nextAttackTime;
    private State curState = State.Move;
    private bool isInitialized = false;

    private const float LowOxygen = 10f;
    private const float BreatheDuration = 1f;
    private const float AttackCooldown = 0.5f;

    private void Start() {
        GameManager.Instance.InitializePlayer(this);
    }

    private void Update() {
        if (!isInitialized) return;

        if (breatheTime == 0f) {
            PlayerStatus.Instance.Update();
        }

        if (curState != State.Breathe && (PlayerStatus.Instance.Oxygen < LowOxygen || stageManager.isCleared)) {
            ReleaseFish();
            curState = State.Breathe;
        }

        switch (curState) {
            case State.Move:
                HandleMoveState();
                break;
            case State.Attack:
                HandleAttackState();
                break;
            case State.Breathe:
                HandleBreatheState();
                break;
        }
    }

    public void Initialize(StageManager stageManager) {
        this.stageManager = stageManager;
        ReleaseFish();
        PlayerStatus.Instance.Initialize();
        curState = State.Move;
        oxygenTank = null;
        breatheTime = 0f;
        nextAttackTime = 0f;
        isInitialized = true;
    }

    private void HandleMoveState() {
        if (targetFish == null || !targetFish.isActiveAndEnabled) {
            targetFish = stageManager.FindNearestFish(transform.position);
            if (targetFish == null) {
                Debug.LogError("PlayerFSM.HandleMoveState::Can not find nearest fish");
                return;
            }
        }

        var distance = Vector2.Distance(transform.position, targetFish.transform.position);
        if (distance <= PlayerStatus.Instance.AttackReach) {
            targetFish.IsMovementPaused = true;
            curState = State.Attack;
        } else {
            MoveTowards(targetFish.transform.position, out _);
        }
    }
    
    private void HandleAttackState() {
        if (targetFish == null || !targetFish.isActiveAndEnabled ||
            Vector2.Distance(transform.position, targetFish.transform.position) > PlayerStatus.Instance.AttackReach) {
            ReleaseFish();
            curState = State.Move;
            return;
        }

        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + AttackCooldown;

        targetFish.TakeDamage(PlayerStatus.Instance.AttackPower);
        if (targetFish.Health <= 0) {
            stageManager.CatchFish(targetFish);
            targetFish = null;
            curState = State.Move;
        }
    }
    
    private void HandleBreatheState() {
        if (oxygenTank == null || !oxygenTank.gameObject.activeInHierarchy) {
            oxygenTank = stageManager.FindNearestOxygenTank(transform.position);
            if (oxygenTank == null) {
                Debug.LogError("PlayerFSM.HandleBreatheState::Can not find nearest oxygen tank");
                return;
            }
            breatheTime = 0f;
        }

        MoveTowards(oxygenTank.position, out var isArrived);
        if (!isArrived) return;

        if (breatheTime == 0f) {
            oxygenAtArrival = PlayerStatus.Instance.Oxygen;
        }
        breatheTime += Time.deltaTime;
        PlayerStatus.Instance.RefillOxygen(oxygenAtArrival, breatheTime / BreatheDuration);

        if (breatheTime < BreatheDuration) return;

        oxygenTank = null;
        breatheTime = 0f;
        curState = State.Move;
        BreatheCompleted?.Invoke();
    }

    private void MoveTowards(Vector3 dest, out bool isArrived) {
        transform.position = Vector3.MoveTowards(transform.position, dest, PlayerStatus.Instance.MoveSpeed * Time.deltaTime);
        isArrived = transform.position == dest;
    }

    private void ReleaseFish() {
        if (targetFish == null) return;

        targetFish.IsMovementPaused = false;
        targetFish = null;
    }
}