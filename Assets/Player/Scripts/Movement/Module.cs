using System;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Module
{
    protected ModuleFSM _fsm;
    public ModuleKeybindData _data;
    
    public Action OnExitModule;
    
    public ModuleKeybindData Data => _data;

    protected Module(ModuleFSM fsm, ModuleKeybindData data)
    {
        _fsm = fsm;
        _data = data;
    }
    
    public virtual void OnEnter() {}
    public virtual void OnUpdate() {}
    public virtual void OnExit() => OnExitModule?.Invoke();
    
    // public virtual void OnKeyPressed(ModuleKeybindData context) {}
    // public virtual void OnKeyHeld(ModuleKeybindData context) {}
    // public virtual void OnKeyReleased(ModuleKeybindData context) {}
}