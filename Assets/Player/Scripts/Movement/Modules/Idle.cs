using UnityEngine;

namespace Modules
{
    public class Idle : Module
    {
        public Idle(ModuleFSM fsm) : base(fsm, new ModuleKeybindData(ModuleNames.Idle)) { }

        public override void OnEnter()
        {
            Debug.Log("and on enter? " + _fsm.Rb.linearVelocityX);
        }

        public override void OnUpdate()
        {
            //Debug.Log("vel in idle:  " + _fsm.Rb.linearVelocityX);
        } 
    }
}