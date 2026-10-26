using UnityEngine;

namespace ModulesData
{
    [CreateAssetMenu(fileName = "MoveData", menuName = "Modules Data/Move Data", order = 1)]
    public class MoveData : ScriptableObject
    {
        public float targetMoveGroundSpeed;
        public float accel;
    }
}

namespace ModulesData
{
}