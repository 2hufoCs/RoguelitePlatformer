using UnityEngine;

public class KOState : State
{
    public KOState(GameObject playerController, float duration) : base(playerController, duration) { }

    public override void OnEnter() {
        base.OnEnter();
        
        Animator.SetTrigger("KO");
        PlayerController.Rigidbody2D.linearVelocityX = 0;
    }
    
    public override void OnUpdate()
    {
        PlayerController.Rigidbody2D.linearVelocityX = 0;
    }
}