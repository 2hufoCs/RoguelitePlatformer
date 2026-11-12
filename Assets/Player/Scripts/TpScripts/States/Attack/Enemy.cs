using UnityEngine;

public class Enemy : MonoBehaviour
{

    [SerializeField] private int _maxHealth;
    private int _health;
    
    [SerializeField] private SpriteRenderer _renderer;
    private PlayerController _player;

    void Awake()
    {
        _player = transform.parent.GetComponent<PlayerController>();
        _health = _maxHealth;
    }

    void TakeDamage(GameplayAction action, PlayerController enemy)
    {
        int damage = action.HitDamage;
        
        _renderer.color = Color.red;
        Invoke(nameof(RollbackColor), 0.25f);
        
        _health = Mathf.Clamp(_health - damage, 0, _maxHealth);
        Debug.Log($"player {_player.name} took {damage} damage, left with {_health} hp");
        if (_health <= 0)
        {
            Debug.Log($"player {_player.name} is dead");
            _player.OnDeath();
        }
        else _player.OnHit(action, enemy);
    }

    public void Stun(GameplayAction action, PlayerController enemy)
    {
        _renderer.color = Color.blueViolet;
        Invoke(nameof(RollbackColor), 0.25f);

        _player.OnAttackBlocked(action, enemy);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("HurtBox")) return;

        PlayerController otherPlayer = other.transform.parent.GetComponent<PlayerController>();
        if (!_player.IsBlocking)
        {
            TakeDamage(otherPlayer.PlayingAction, otherPlayer);
            return;
        }

        Transform enemy = other.transform.parent.Find("Hitbox");
        enemy.GetComponent<Enemy>().Stun(otherPlayer.PlayingAction, otherPlayer);
    }
    
    public void RollbackColor() {
        _renderer.color = Color.white;
    }
}