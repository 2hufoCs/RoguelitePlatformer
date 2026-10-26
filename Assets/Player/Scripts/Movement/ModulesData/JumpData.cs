using UnityEngine;

namespace ModulesData
{
    [CreateAssetMenu(fileName = "JumpData", menuName = "Modules Data/Jump Data", order = 1)]
    public class JumpData : ScriptableObject
    {
        public float initialForce;
        public float heldForce;
        public float maxHeldDuration;
    }
}