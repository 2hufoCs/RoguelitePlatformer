using UnityEngine;

public class BlockStunState : State
{
    private GameplayAction _enemyAction;
    private PlayerController _enemy;

    public BlockStunState(GameObject playerController, GameplayAction enemyAction, PlayerController enemy) : base(playerController,
        enemyAction.BlockStunDuration)
    {
        _enemyAction = enemyAction;
        _enemy = enemy;
    }

    public override void OnEnter()
    {
        base.OnEnter();

        PlayerController.Rigidbody2D.linearVelocity = Vector2.zero;
        
        float dir = _enemy.SpriteRenderer.flipX ? -1 : 1;
        Vector2 force = new Vector2(_enemyAction.BlockForce.x * dir, _enemyAction.BlockForce.y);
        PlayerController.Rigidbody2D.AddForce(force, ForceMode2D.Impulse);
        
        Animator.SetTrigger("HitStun");
    }
}