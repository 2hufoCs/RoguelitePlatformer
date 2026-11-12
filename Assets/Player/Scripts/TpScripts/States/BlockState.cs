using UnityEngine;

public class BlockState : State
{
    public BlockState(GameObject playerController, float duration) : base(playerController, duration) { }

    public override void OnEnter()
    {
        base.OnEnter();

        PlayerController.Rigidbody2D.linearVelocityX = 0;
        Animator.SetTrigger("Block");
    }
}