using UnityEngine;

namespace Modules
{
    public class FrictionAir : Module
    {
        public FrictionAir(ModuleFSM fsm) : base(fsm, new ModuleKeybindData(ModuleNames.FrictionGround)) { }

        public override void OnUpdate()
        {
            float dir = -Mathf.Sign(_fsm.Rb.linearVelocityX);
            _fsm.Rb.AddForceX(dir * _fsm.FrictionAirData.deccelForce * Time.fixedDeltaTime);

            if (Mathf.Abs(_fsm.Rb.linearVelocityX) < .01f) // Friction stopped player, switch to idle
            {
                _fsm.Rb.linearVelocityX = 0;
                OnExit();
            }
        }
    }
}