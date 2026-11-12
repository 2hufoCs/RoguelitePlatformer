using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour {

    [SerializeField] private float _speed;
    [SerializeField] private float _airControl;
    [SerializeField] private float _jumpForce;
    [SerializeField] private float _groundCheckDistance;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private PolygonCollider2D _hurtBox;
    
    // Combo actions
    [SerializeField] private List<GameplayAction> _comboActions;
    private GameplayAction _currentAction;
    private GameplayAction _nextAction;
    
    private Rigidbody2D _rigidbody2D;
    private SpriteRenderer _spriteRenderer;
    private State _currentState;
    private InputController _inputController;
    private Sprite _lastSprite;
    private readonly List<Vector2> _points = new();

    public Action OnDeath;
    public Action<GameplayAction, PlayerController> OnHit;
    public Action<GameplayAction, PlayerController> OnAttackBlocked;
    
    public Rigidbody2D Rigidbody2D => _rigidbody2D;
    public SpriteRenderer SpriteRenderer => _spriteRenderer;
    public float Speed => _speed;
    public float JumpForce => _jumpForce;
    public float AirControl => _airControl;
    public bool IsGrounded {
        get {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, _groundCheckDistance, _groundLayer);
            return hit.collider != null;
        }
    }
    public bool IsBlocking => _currentState is BlockState;

    public List<GameplayAction> ComboActions => _comboActions;

    public GameplayAction PlayingAction
    {
        get => _currentAction;
        set => _currentAction = value;
    }    
    public GameplayAction NextAction
    {
        get => _nextAction;
        set => _nextAction = value;
    }
    

    private void Awake() {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _inputController = GetComponent<InputController>();

        _nextAction = _comboActions[0];
        
        SwitchState(new IdleState(gameObject, 1, true));
    }

    void OnEnable()
    {
        OnDeath += Die;
        OnHit += (action, enemy) => SwitchState(new HitStunState(gameObject, action, enemy));
        OnAttackBlocked += (action, enemy) => SwitchState(new BlockStunState(gameObject, action, enemy));
    }

    void OnDisable()
    {
        OnDeath -= Die;
        OnHit -= (action, enemy) => SwitchState(new HitStunState(gameObject, action, enemy));
        OnAttackBlocked -= (action, enemy) => SwitchState(new BlockStunState(gameObject, action, enemy));
    }

    private void Update() {
        _currentState.OnUpdate();

        bool interruptible = _currentState is MoveState or IdleState;
        
        // Jump, rise, fall and land
        if (_currentState is LandingState && _currentState.IsFinished)
            SwitchState(new IdleState(gameObject, 1));
        if (_currentState is JumpFall && IsGrounded)
            SwitchState(new LandingState(gameObject, .15f));
        if (_currentState is JumpRise && _rigidbody2D.linearVelocityY < 0)
            SwitchState(new JumpFall(gameObject, .1f)); 
        if (_currentState is JumpState && _currentState.IsFinished)
            SwitchState(new JumpRise(gameObject, .1f));
        if (interruptible && _inputController.IsJumping.Value && IsGrounded)
            SwitchState(new JumpState(gameObject, .2f));
        
        // Move
        if (_currentState is IdleState && _inputController.Move.x != 0)
            SwitchState(new MoveState(gameObject, 1));
        if (_currentState is MoveState && Mathf.Abs(_inputController.Move.x) < .01f)
            SwitchState(new IdleState(gameObject, 1));

        // Attack
        if (interruptible)
        {
            if (_inputController.IsAttacking.Value)
                SwitchState(new AttackState(gameObject));
            else
                _nextAction = _comboActions[0]; // Reset combo
        } 
            
        if (_currentState is AttackState { IsFinished: true })
            SwitchState(new IdleState(gameObject, 1));
        
        // Block
        if (interruptible &&  _inputController.IsBlocking.Value)
            SwitchState(new BlockState(gameObject, 1));
        if (_currentState is BlockState { IsFinished: true })
            SwitchState(new IdleState(gameObject, 1));
        
        // Stuns
        if (_currentState is HitStunState { IsFinished: true } or BlockStunState { IsFinished: true })
            SwitchState(new IdleState(gameObject, 1));
    }
    
    void Die() => SwitchState(new KOState(gameObject, 1));
    
    private void SwitchState(State state)
    {
        //if (_currentState.GetType() == state.GetType()) return;
        
        _currentState?.OnExit();
        _currentState = state;
        _currentState?.OnEnter();
        // Debug.Log("entering state : " + _currentState);
    }

    private bool _hurtBoxActive;

    public void OnAttackActive() {
        _hurtBoxActive = true;
        _lastSprite = null;
        _hurtBox.enabled = true;
    }

    public void OnAttackFinished() {
        _hurtBoxActive = false;
        _hurtBox.enabled = false;
    }

    private void LateUpdate() {
        if (!_hurtBoxActive) return;
        
        Sprite sprite = _spriteRenderer.sprite;
        if (sprite == _lastSprite) return;
        _lastSprite = sprite;

        int shapeCount = sprite != null ? sprite.GetPhysicsShapeCount() : 0;
        _hurtBox.pathCount = shapeCount;

        for (int i = 0; i < shapeCount; i++) {
            sprite.GetPhysicsShape(i, _points);

            if (_spriteRenderer.flipX)
                for (int p = 0; p < _points.Count; p++)
                    _points[p] = new Vector2(-_points[p].x, _points[p].y);

            _hurtBox.SetPath(i, _points);
        }
        
        //Debug.Break();
    }
}