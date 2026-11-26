using Player;
using UnityEngine;

public class PlayerFSM : MonoBehaviour {
    public enum State {
        Move,
        Attack,
        Breathe
    }

    private State curState = State.Move;
    private float moveSpeed = 5f;
    private float attackReach = 5f;
    private readonly PlayerStatus playerStatus = new PlayerStatus();

    private void Start() {
        Initialize();
    }

    private void Update() {
        playerStatus.Update();

        switch (curState) {
            case State.Move:
                break;
            case State.Attack:
                break;
            case State.Breathe:
                break;
            default:
                Debug.LogError("PlayerFSM.Update::Not implemented state");
                break;
        }
    }

    public void Initialize() {
        playerStatus.Initialize();
    }

    private void HandleMoveState() {
        
    }
    
    private void HandleAttackState() {
        
    }
    
    private void HandleBreatheState() {
        
    }
}