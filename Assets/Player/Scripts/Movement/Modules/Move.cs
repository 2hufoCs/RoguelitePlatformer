using UnityEngine;
using UnityEngine.InputSystem;

namespace Modules
{
    public class Move : Module
    {
        public Move(ModuleFSM fsm) : base(fsm) { }

        public override void OnEnter() => Debug.Log("entered walk state");
        public override void OnUpdate() => Debug.Log("executing walk update");
        public override void OnExit() => Debug.Log("exited walk state");
    
        public override void OnKeyPressed(InputAction.CallbackContext context)
        {
            _fsm.Rb.linearVelocityX = context.ReadValue<Vector2>().x * _fsm.MoveData.moveSpeed;
            Debug.Log("start walking");
        }

        public override void OnKeyHeld(InputAction.CallbackContext context) => Debug.Log("holding walk key");

        public override void OnKeyReleased(InputAction.CallbackContext context)
        {
            _fsm.Rb.linearVelocityX = 0;
            Debug.Log("stop walking");
        }
    }
}