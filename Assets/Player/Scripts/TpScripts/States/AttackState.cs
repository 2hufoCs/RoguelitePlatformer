using UnityEngine;

public class AttackState : State {
    public AttackState(GameObject playerController) : base(playerController, true) { }

    public override void OnEnter() {
        base.OnEnter();
        
        InputController.IsAttacking.Stop();
        
        GameplayAction currentAction = PlayerController.NextAction;
        
        Animator.runtimeAnimatorController = currentAction.animatorOverrideController;

        PlayerController.Rigidbody2D.linearVelocityX = 0;
        Animator.SetTrigger("Attack");
        
        int index = PlayerController.ComboActions.IndexOf(PlayerController.NextAction) + 1;
        if (index >= PlayerController.ComboActions.Count) index = 0;
        PlayerController.NextAction = PlayerController.ComboActions[index];
        
        PlayerController.PlayingAction = currentAction;
    }
}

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