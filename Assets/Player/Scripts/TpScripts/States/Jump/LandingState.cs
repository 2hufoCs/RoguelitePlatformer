using UnityEngine;

public class LandingState : State
{
    public LandingState(GameObject host, float duration = -1) : base(host, duration) { }

    public override void OnEnter()
    {
        base.OnEnter();
        
        Animator.SetTrigger("Land");
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        PlayerController.Rigidbody2D.linearVelocityX = 0;
        if (Duration <= 0) OnExit();
    }
}