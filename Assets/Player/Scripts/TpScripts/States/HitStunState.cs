using UnityEngine;

public class HitStunState : State
{
    private GameplayAction _enemyAction;
    private PlayerController _enemy;

    public HitStunState(GameObject playerController, GameplayAction enemyAction, PlayerController enemy) : base(playerController,
        enemyAction.HitStunDuration)
    {
        _enemyAction = enemyAction;
        _enemy = enemy;
    }

    public override void OnEnter()
    {
        base.OnEnter();

        PlayerController.Rigidbody2D.linearVelocity = Vector2.zero;
        
        float dir = _enemy.SpriteRenderer.flipX ? -1 : 1;
        Vector2 force = new Vector2(_enemyAction.HitForce.x * dir, _enemyAction.HitForce.y);
        PlayerController.Rigidbody2D.AddForce(force, ForceMode2D.Impulse);
        
        Animator.SetTrigger("HitStun");
    }
}