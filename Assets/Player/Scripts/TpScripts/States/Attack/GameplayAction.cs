using UnityEngine;

[CreateAssetMenu(fileName = "GameplayAction", menuName = "Actions/Gameplay Action")]
public class GameplayAction : ScriptableObject
{
    public AnimatorOverrideController animatorOverrideController;
    public AnimationClip animationClip;
    public float AnimDuration;
    
    [Header("Attack")]
    public int HitDamage;
    public Vector2 HitForce;
    public float HitStunDuration;

    [Header("Block")] 
    public Vector2 BlockForce;
    public float BlockStunDuration;
}