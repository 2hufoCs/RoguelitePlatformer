using System.Collections.Generic;
using UnityEngine;
using Modules;
using ModulesData;

public class ModuleFSM : MonoBehaviour
{
    #region Fields
    
    [SerializeField] private Rigidbody2D _rb;
    
    private Module _activeModule; // Current module
    
    [Header("Modules data")]
    [SerializeField] private MoveData _moveData;
    
    
    #endregion Fields
    
    
    
    #region Properties
    
    
    // References
    public Rigidbody2D Rb => _rb;
    
    // Module data
    public MoveData MoveData => _moveData;
    
    #endregion Properties

    
    
    // Update is called once per frame
    void Update()
    {
        _activeModule?.OnUpdate();
        string activeModuleName = nameof(_activeModule);
        
        // Look through all inputs in input buffer controller, in order
        foreach (ModuleKeybindData data in InputBufferController.BufferList)
        {
            CheckTransitions(data);
            
            // After all transitions have been checked, if new active module, stop looking through buffer list
            if (nameof(_activeModule) == activeModuleName)
            {
                InputBufferController.Remove(data);
                break;
            }
        }
    }

    void CheckTransitions(ModuleKeybindData data)
    {
        if (_activeModule is not Move && data.moduleName == ModuleNames.Move) SwitchModule(new Move(this)); // Any to walk
    }
    
    void SwitchModule(Module module)
    {
        _activeModule?.OnExit();
        _activeModule = module;
        _activeModule?.OnEnter();
    }
}