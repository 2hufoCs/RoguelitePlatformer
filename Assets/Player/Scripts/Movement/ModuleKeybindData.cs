using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ModuleKeybindData
{
    public ModuleNames moduleName;
    
    public KeybindContext keyToPress;
    public List<KeybindContext> keysToHold;
    

    public ModuleKeybindData(ModuleNames moduleName, Keybind keyToPress, List<Keybind> keysToHold)
    {
        this.moduleName = moduleName;
        this.keyToPress = new KeybindContext(keyToPress, false, false, false);

        this.keysToHold = new();
        foreach (Keybind keybind in keysToHold)
            this.keysToHold.Add(new KeybindContext(keybind, false, false, false));
    }

    public ModuleKeybindData(ModuleNames moduleName, Keybind keyToPress)
    {
        this.moduleName = moduleName;
        this.keyToPress = new KeybindContext(keyToPress, false, false, false);
    }
}

[Serializable]
public class KeybindContext
{
    public Keybind keybind;
    
    public bool performed;
    public bool held;
    public bool released;

    public KeybindContext(Keybind keybind, bool performed, bool held, bool released)
    {
        this.keybind = keybind;
        this.performed = performed;
        this.held = held;
        this.released = released;
    }
}

public enum Keybind
{
    Horizontal, 
    Up,
    Down,
    Jump
}

public enum ModuleNames
{
    Move, 
    Jump
}