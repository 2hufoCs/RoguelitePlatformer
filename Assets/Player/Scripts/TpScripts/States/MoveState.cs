using UnityEngine;

public class MoveState : State {
    public MoveState(GameObject host, float duration = -1) : base(host, duration) { }

    public override void OnEnter()
    {
        base.OnEnter();
        
        Animator.SetTrigger("Move");
    }

    public override void OnUpdate() {
        base.OnUpdate();
        
        PlayerController.Rigidbody2D.linearVelocityX = InputController.Move.x * PlayerController.Speed;
    }
}