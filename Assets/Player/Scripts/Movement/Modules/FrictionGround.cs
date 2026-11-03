using UnityEngine;

namespace Modules
{
    public class FrictionGround : Module
    {
        private float _lastXVel;
        
        public FrictionGround(ModuleFSM fsm) : base(fsm, new ModuleKeybindData(ModuleNames.FrictionGround)) { }

        public override void OnEnter()
        {
            //Debug.Log("if called, why isn't updated on first frame???");
            _lastXVel = _fsm.Rb.linearVelocityX;
        }
        
        public override void OnUpdate()
        {
            float dir = Mathf.Sign(_fsm.Rb.linearVelocityX);
            _fsm.Rb.AddForceX(-dir * _fsm.FrictionGroundData.deccelForce);
            
            
            
            
            Debug.Log($"x vel: {_fsm.Rb.linearVelocityX}, previous vel:  {_lastXVel}");
            
            if (Mathf.Abs(Mathf.Sign(_fsm.Rb.linearVelocityX) - Mathf.Sign(_lastXVel)) > .01f) // Friction stopped player, switch to idle
            {
                _fsm.Rb.linearVelocityX = 0;
                OnExit();
            }
            
            _lastXVel = _fsm.Rb.linearVelocityX;
        }

        public override void OnExit()
        {
            Debug.Log("exiting friction ground");
            base.OnExit();
        }
    }
    
    // Clamp
    // if (dir < 0) _fsm.Rb.linearVelocityX = Mathf.Clamp(_fsm.Rb.linearVelocityX, float.MinValue, 0);
    // else _fsm.Rb.linearVelocityX = Mathf.Clamp(_fsm.Rb.linearVelocityX, 0, float.MaxValue);
}

namespace Modules
{
}