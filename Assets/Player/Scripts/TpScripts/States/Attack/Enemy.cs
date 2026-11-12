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

    void TakeDamage(int damage)
    {
        _health = Mathf.Clamp(_health - damage, 0, _maxHealth);
        Debug.Log($"player {_player.name} took {damage} damage, left with {_health} hp");
        if (_health <= 0)
        {
            Debug.Log($"player {_player.name} is dead");
            _player.OnDeath();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("HurtBox")) {
            _renderer.color = Color.red;
            Invoke(nameof(RollbackColor), 0.25f);
            TakeDamage(other.transform.parent.GetComponent<PlayerController>().PlayingAction.Damage);
        }
    }
    
    private void RollbackColor() {
        _renderer.color = Color.white;
    }
}