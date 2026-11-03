using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ModuleKeybindData
{
    [SerializeField] private ModuleNames moduleName;
    [SerializeField] private bool addBufferTime = true;
    //public bool isExecuted;
    
    [SerializeField] private KeybindContext keyToPress;
    [SerializeField] private List<KeybindContext> keysToHold;
    
    public ModuleNames ModuleName => moduleName;
    public bool AddBufferTime => addBufferTime;
    public KeybindContext KeyToPress => keyToPress;
    public List<KeybindContext> KeysToHold => keysToHold;
    

    public ModuleKeybindData(ModuleNames moduleName, float contextValue, Keybind keyToPress, List<Keybind> keysToHold)
    {
        this.moduleName = moduleName;
        this.keyToPress = new KeybindContext(keyToPress, contextValue, false, false, false);

        this.keysToHold = new();
        foreach (Keybind keybind in keysToHold)
            this.keysToHold.Add(new KeybindContext(keybind, contextValue, false, false, false));
    }

    public ModuleKeybindData(ModuleNames moduleName, Keybind keyToPress, float contextValue)
    {
        this.moduleName = moduleName;
        this.keyToPress = new KeybindContext(keyToPress, contextValue, false, false, false);
    }

    public ModuleKeybindData(ModuleNames moduleName)
    {
        this.moduleName = moduleName;
    }
}

[Serializable]
public class KeybindContext
{
    public Keybind keybind;
    [HideInInspector] public float contextValue;
    
    public bool performed;
    public bool held;
    public bool released;

    public KeybindContext(Keybind keybind, float contextValue, bool performed, bool held, bool released)
    {
        this.keybind = keybind;
        this.contextValue = contextValue;
        this.performed = performed;
        this.held = held;
        this.released = released;
    }
}

[Flags] public enum Keybind
{
    Nothing = 0,
    Horizontal = 1, 
    Up = 1 << 1,
    Down = 1 << 2,
    Jump = 1 << 3
}

[Flags] public enum ModuleNames
{
    Idle = 1,
    MoveAir = 1 << 1,
    MoveGround = 1 << 2,
    FrictionAir = 1 << 3,
    FrictionGround = 1 << 4,
    
    Jump = 1 << 5
}