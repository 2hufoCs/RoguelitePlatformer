using UnityEngine;

public class JumpFall : State
{
    public JumpFall(GameObject host, float duration = -1) : base(host, duration) { }
    
    public override void OnEnter()
    {
        base.OnEnter();
        
        Animator.SetTrigger("JumpFall");
    }
    
    public override void OnUpdate() {
        base.OnUpdate();
        
        float velocity = InputController.Move.x * PlayerController.AirControl;
        PlayerController.Rigidbody2D.linearVelocity = new Vector2(velocity, PlayerController.Rigidbody2D.linearVelocity.y);
    }
}