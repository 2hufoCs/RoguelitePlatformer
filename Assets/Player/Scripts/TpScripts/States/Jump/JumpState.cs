using UnityEngine;

public class JumpState : State {
    public JumpState(GameObject host, float duration = -1) : base(host, duration) { }

    public override void OnEnter() {
        base.OnEnter();
        
        Animator.SetTrigger("Jump");

        PlayerController.Rigidbody2D.linearVelocityX = 0;
    }
}