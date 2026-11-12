using UnityEngine;

public class IdleState : State
{
    private bool defaultCall;

    public IdleState(GameObject host, float duration = -1, bool defaultCall = false) : base(host, duration)
    {
        this.defaultCall = defaultCall;
    }
    
    public override void OnEnter()
    {
        base.OnEnter();

        PlayerController.Rigidbody2D.linearVelocityX = 0;
        if (!defaultCall) Animator.SetTrigger("Idle");
    }

    public override void OnUpdate()
    {
        PlayerController.Rigidbody2D.linearVelocityX = 0;
    }
}