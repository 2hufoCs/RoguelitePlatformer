using UnityEngine;

namespace Modules
{
    public class FrictionAir : Module
    {
        public FrictionAir(ModuleFSM fsm) : base(fsm, new ModuleKeybindData(ModuleNames.FrictionGround)) { }

        public override void OnUpdate()
        {
            // Debug.Log("before add force:  " + _fsm.Rb.linearVelocityX);
            //
            // float dir = Mathf.Sign(_fsm.Rb.linearVelocityX);
            // _fsm.Rb.AddForceX(-dir * _fsm.FrictionAirData.deccelForce);
            //
            // // Clamp
            // // if (dir < 0) _fsm.Rb.linearVelocityX = Mathf.Clamp(_fsm.Rb.linearVelocityX, float.MinValue, 0);
            // // else _fsm.Rb.linearVelocityX = Mathf.Clamp(_fsm.Rb.linearVelocityX, 0, float.MaxValue);
            //
            // Debug.Log("after add force:  " + _fsm.Rb.linearVelocityX);
            //
            // if (Mathf.Abs(Mathf.Sign(_fsm.Rb.linearVelocityX) - Mathf.Sign(dir)) > .01f) // Friction stopped player, switch to idle
            // {
            //     _fsm.Rb.linearVelocityX = 0;
            //     OnExit();
            // }
        }
    }
}