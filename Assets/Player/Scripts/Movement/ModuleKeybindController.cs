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
                //Debug.Log("enqueuing input");
                InputBufferController.Enqueue(data);
            }
        }
            
        // After reset, performed and released go back to false if they were true
        ResetKeybindStates();
    }

    public void OnMoveHorizontal(InputAction.CallbackContext ctxt) => UpdateKeybindStates(ctxt, Keybind.Horizontal);
    public void OnJump(InputAction.CallbackContext ctxt) =>  UpdateKeybindStates(ctxt, Keybind.Jump);

    private void UpdateKeybindStates(InputAction.CallbackContext ctxt, Keybind keybind)
    {
        foreach (ModuleKeybindData data in _keybindData)
        {
            bool areKeysHeld = true;
            
            // For key to press
            if (data.KeyToPress.keybind == keybind)
            {
                data.KeyToPress.contextValue = ctxt.ReadValue<float>();
                data.KeyToPress.performed = ctxt.performed;
                data.KeyToPress.held = ctxt.performed;
                data.KeyToPress.released = ctxt.canceled;
            }
            
            // For keys to hold
            foreach (KeybindContext keybindContext in data.KeysToHold)
            {
                if (keybindContext.keybind == keybind)
                {
                    keybindContext.contextValue = ctxt.ReadValue<float>();
                    keybindContext.performed = ctxt.performed;
                    keybindContext.held = ctxt.performed;
                    keybindContext.released = ctxt.canceled;
                    areKeysHeld &= keybindContext.held;
                }
            }

            //data.isExecuted = data.KeyToPress.performed && areKeysHeld;
        }

        ModuleFSM.OnKeybindContextUpdated(keybind, ctxt);
    }

    private void ResetKeybindStates()
    {
        foreach (ModuleKeybindData data in _keybindData)
        {
            data.KeyToPress.performed = false;
            data.KeyToPress.released = false;

            foreach (KeybindContext keybindContext in data.KeysToHold)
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
        bool isKeyPressed = data.KeyToPress.performed;
        bool areKeysHeld = true;
        foreach (KeybindContext keybind in data.KeysToHold)
        {
            if (!keybind.held) areKeysHeld = false;
        }
        
        //data.isExecuted = isKeyPressed && areKeysHeld;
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