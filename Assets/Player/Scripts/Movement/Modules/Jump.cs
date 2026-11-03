using UnityEngine;

namespace Modules
{
    public class Jump : Module
    {
        private float _maxHeldTimer;
        
        public Jump(ModuleFSM fsm, ModuleKeybindData data) : base(fsm, data) { }

        public override void OnEnter()
        {
            //Debug.Log("yipeee, starting jump");
            _fsm.Rb.AddForce(_fsm.JumpData.initialForce * Vector2.up,  ForceMode2D.Impulse);
            _maxHeldTimer = _fsm.JumpData.maxHeldDuration;
        }

        public override void OnUpdate()
        {
            _maxHeldTimer -= Time.deltaTime;
            //Debug.Log("jumping");
        }
    }
}