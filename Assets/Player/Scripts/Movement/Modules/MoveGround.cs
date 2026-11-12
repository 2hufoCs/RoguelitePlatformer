using UnityEngine;
using UnityEngine.InputSystem;

namespace Modules
{
    public class MoveGround : Module
    {
        public MoveGround(ModuleFSM fsm, ModuleKeybindData data) : base(fsm, data) { }

        public override void OnUpdate()
        {
            float targetSpeed = _fsm.MoveGroundData.targetMoveGroundSpeed * _data.KeysToHold[0].contextValue;
            float velDiff = targetSpeed - _fsm.Rb.linearVelocityX;
            float force = Mathf.Pow(Mathf.Abs(velDiff), _fsm.MoveGroundData.accel) * Mathf.Sign(velDiff);
            _fsm.Rb.AddForceX(force * Time.fixedDeltaTime);
            Debug.Log("hopefully this isn't called during friction stuff");
        }
    }
}