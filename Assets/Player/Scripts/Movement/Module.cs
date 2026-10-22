using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Module
{
    protected ModuleFSM _fsm;

    public Module(ModuleFSM fsm)
    {
        _fsm = fsm;
    }
    
    public virtual void OnEnter() {}
    public virtual void OnUpdate() {}
    public virtual void OnExit() {}
    
    public virtual void OnKeyPressed(InputAction.CallbackContext context) {}
    public virtual void OnKeyHeld(InputAction.CallbackContext context) {}
    public virtual void OnKeyReleased(InputAction.CallbackContext context) {}
}