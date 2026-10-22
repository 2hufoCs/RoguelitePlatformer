using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ModuleKeybindController : MonoBehaviour
{
    [SerializeField] private List<ModuleKeybindData> _keybindData;

    // private InputAction.CallbackContext _horizontalCtxt;
    // private InputAction.CallbackContext _upCtxt;
    // private InputAction.CallbackContext _downCtxt;
    // private InputAction.CallbackContext _jumpCtxt;

    private void Update()
    {
        foreach (ModuleKeybindData data in _keybindData)
        {
            if (CheckForModuleKeybind(data))
            {
                Debug.Log("enqueuing input");
                InputBufferController.Enqueue(data);
            }
        }
            
        ResetKeybindStates();
    }

    public void OnMoveHorizontal(InputAction.CallbackContext ctxt)
    {
        UpdateKeybindStates(ctxt, Keybind.Horizontal);
    }

    private void UpdateKeybindStates(InputAction.CallbackContext ctxt, Keybind keybind)
    {
        foreach (ModuleKeybindData data in _keybindData)
        {
            // For key to press
            if (data.keyToPress.keybind == keybind) 
            {
                data.keyToPress.performed = ctxt.performed;
                data.keyToPress.held = ctxt.performed;
                data.keyToPress.released = ctxt.canceled;
            }
            
            // For keys to hold
            foreach (KeybindContext keybindContext in data.keysToHold)
            {
                if (keybindContext.keybind == keybind)
                {
                    keybindContext.performed = ctxt.performed;
                    keybindContext.held = ctxt.performed;
                    keybindContext.released = ctxt.canceled;
                }
            }
        }
    }

    private void ResetKeybindStates()
    {
        foreach (ModuleKeybindData data in _keybindData)
        {
            data.keyToPress.performed = false;
            data.keyToPress.released = false;

            foreach (KeybindContext keybindContext in data.keysToHold)
            {
                keybindContext.performed = false;
                keybindContext.released = false;
            }
        }
    }

    
    /// <summary>
    /// Checks if keyToPress and keysToHold requirements are met.
    /// </summary>
    /// <param name="data"></param>
    private bool CheckForModuleKeybind(ModuleKeybindData data)
    {
        bool isKeyPressed = data.keyToPress.performed;
        bool areKeysHeld = true;
        foreach (KeybindContext keybind in data.keysToHold)
        {
            if (!keybind.held) areKeysHeld = false;
        }
        
        return isKeyPressed && areKeysHeld;
    }

    // private InputAction.CallbackContext GetInputContext(Keybind keybind)
    // {
    //     switch (keybind)
    //     {
    //         case Keybind.Horizontal: return _horizontalCtxt;
    //         case Keybind.Up: return _upCtxt;
    //         case Keybind.Down: return _downCtxt;
    //         case Keybind.Jump: return _jumpCtxt;
    //     }
    //     Debug.LogError($"keybind {keybind} not registered in ModuleKeybindController: you probably forgot to add another case to the switch for it");
    //     return new InputAction.CallbackContext();
    // }
}