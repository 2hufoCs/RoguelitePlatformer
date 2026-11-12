using UnityEngine;

public class JumpRise : State
{
    public JumpRise(GameObject host, float duration = -1) : base(host, duration) { }
    
    public override void OnEnter()
    {
        base.OnEnter();
        
        Animator.SetTrigger("JumpRise");
        
        PlayerController.Rigidbody2D.AddForce(Vector2.up * PlayerController.JumpForce,  ForceMode2D.Impulse);
    }
    
    public override void OnUpdate() {
        base.OnUpdate();
        
        float velocity = InputController.Move.x * PlayerController.AirControl;
        PlayerController.Rigidbody2D.linearVelocity = new Vector2(velocity, PlayerController.Rigidbody2D.linearVelocity.y);
    }
}