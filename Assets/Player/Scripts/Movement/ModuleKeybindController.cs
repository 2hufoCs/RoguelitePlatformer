using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ModuleKeybindController : MonoBehaviour
{
    [SerializeField] private List<ModuleKeybindData> _keybindData;
    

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
            bool wasExecutedPreviously = CheckForModuleKeybind(data);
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

            bool isExecutedNow = CheckForModuleKeybind(data);
            if (wasExecutedPreviously && !isExecutedNow)
            {
                InputBufferController.Remove(data);
            }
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

    private ModuleKeybindData LookForModuleKeybind(Keybind keybind)
    {
        foreach (ModuleKeybindData data in _keybindData)
        {
            if (data.KeysToHold.Count == 0) continue;
            if (data.KeysToHold[0].keybind == keybind) return data;
        }

        return null;
    }


    /// <summary>
    /// Checks if keyToPress and keysToHold requirements are met.
    /// </summary>
    /// <param name="data"></param>
    private bool CheckForModuleKeybind(ModuleKeybindData data)
    {
        bool isKeyPressed = data.KeyToPress.performed || data.KeyToPress.keybind == Keybind.Nothing;
        bool areKeysHeld = true;
        foreach (KeybindContext keybind in data.KeysToHold)
        {
            if (!keybind.held) areKeysHeld = false;
        }

        return isKeyPressed && areKeysHeld;
    }
}