using UnityEngine;

[CreateAssetMenu(fileName = "GameplayAction", menuName = "Actions/Gameplay Action")]
public class GameplayAction : ScriptableObject
{
    public AnimatorOverrideController animatorOverrideController;
    public AnimationClip animationClip;
    public int Damage;
    public float Duration;
    public Vector2 Force;
}