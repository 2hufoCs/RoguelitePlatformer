using UnityEngine;

namespace Modules
{
    public class MoveAir : Module
    {
        public MoveAir(ModuleFSM fsm, ModuleKeybindData data) : base(fsm, data) { }
        
        public override void OnUpdate()
        {
            float targetSpeed = _fsm.MoveAirData.targetMoveGroundSpeed * _data.KeysToHold[0].contextValue;
            float velDiff = targetSpeed - _fsm.Rb.linearVelocityX;
            float force = Mathf.Pow(Mathf.Abs(velDiff), _fsm.MoveAirData.accel) * Mathf.Sign(velDiff);
            _fsm.Rb.AddForceX(force * Time.fixedDeltaTime);
        }
    }
}