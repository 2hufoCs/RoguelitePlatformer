using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerStates : MonoBehaviourSingleton<PlayerStates>
{
    [SerializeField] private Rigidbody2D _rb;
    
    [Header("Collisions")]
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private Collider2D _groundTriggerCheck;
    
    public bool IsGrounded => _groundTriggerCheck.IsTouchingLayers(_groundLayer);
    public bool IsFalling => !IsGrounded && _rb.linearVelocityY < -.01f;

}
