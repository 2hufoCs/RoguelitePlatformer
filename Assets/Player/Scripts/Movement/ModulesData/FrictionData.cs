using UnityEngine;

namespace ModulesData
{
    [CreateAssetMenu(fileName = "FrictionData", menuName = "Modules Data/Friction Data", order = 1)]
    public class FrictionData : ScriptableObject
    {
        public float deccelForce;
    }
}