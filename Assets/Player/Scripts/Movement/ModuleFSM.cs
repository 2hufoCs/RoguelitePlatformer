using System;
using System.Collections.Generic;
using UnityEngine;
using Modules;
using ModulesData;
using UnityEngine.InputSystem;

public class ModuleFSM : MonoBehaviour
{
    #region Fields
    
    [SerializeField] private Rigidbody2D _rb;
    
    private Module _activeModule; // Current module

    [Header("Module group flags")] 
    [SerializeField] private ModuleNames _noInputModules;
    [SerializeField] private ModuleNames _interruptibleModules;
    
    [Header("Modules data")]
    [SerializeField] private MoveData _moveGroundData;
    [SerializeField] private MoveData _moveAirData;
    [SerializeField] private FrictionData _frictionGroundData;
    [SerializeField] private FrictionData _frictionAirData;
    
    [SerializeField] private JumpData _jumpData;
    
    #endregion Fields
    
    
    
    #region Properties
    
    // References
    public Rigidbody2D Rb => _rb;
    public Module ActiveModule => _activeModule;
    
    // Module data
    public MoveData MoveGroundData => _moveGroundData;
    public MoveData MoveAirData => _moveAirData;
    public FrictionData FrictionGroundData => _frictionGroundData;
    public FrictionData FrictionAirData => _frictionAirData;
    
    public JumpData JumpData => _jumpData;
    
    #endregion Properties

    public static Action<Keybind, InputAction.CallbackContext> OnKeybindContextUpdated;

    private void OnEnable()
    {
        OnKeybindContextUpdated += ExecuteKeyEvents;
    }

    private void OnDisable()
    {
        OnKeybindContextUpdated -= ExecuteKeyEvents;
    }

    void Start()
    {
        _activeModule = new Idle(this);
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        _activeModule?.OnUpdate();
        //if (_activeData != null && _activeData.KeyToPress.held) _activeModule?.OnKeyHeld(_activeData);
        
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
        // Debug.Log("active module is " + _activeModule);
        // Debug.Log($"module name: {data.ModuleName.ToString()}, can interrupt: {IsInterruptibleActive()}");
        
        if (data.ModuleName == ModuleNames.MoveGround && IsInterruptibleActive()) // Interruptible to walk
            SwitchModule(new MoveGround(this, data)); 
        if (data.ModuleName == ModuleNames.Jump && PlayerStates.Instance.IsGrounded) // Any to jump
            SwitchModule(new Jump(this, data));
    }
    
    void SwitchModule(Module module)
    {
        // // Already active module, just update data
        if (_activeModule != null && _activeModule.GetType() == module.GetType()) return;
        
        _activeModule?.OnExit();
        _activeModule = module;
        
        // Debug.Log("switching to new module: " + module);

        _activeModule.OnExitModule += ExitToDefaultModule;
        _activeModule.OnEnter();
    }

    bool IsDataActive(ModuleKeybindData data) => _activeModule.Data.ModuleName == data.ModuleName;

    bool IsModuleActive(ModuleNames module) => _activeModule.Data.ModuleName == module;
    
    bool IsInterruptibleActive() => _interruptibleModules.HasFlag(_activeModule.Data.ModuleName);

    void ExitToDefaultModule()
    {
        if (Mathf.Abs(_rb.linearVelocityX) < .01f)
        {
            _activeModule = new Idle(this);
            return;
        }

        ModuleNames moduleToSwitch = (PlayerStates.Instance.IsGrounded) ? ModuleNames.FrictionGround : ModuleNames.FrictionAir;
        _activeModule = (PlayerStates.Instance.IsGrounded) ? new FrictionGround(this) : new FrictionAir(this);
    }

    void ExecuteKeyEvents(Keybind keybind, InputAction.CallbackContext ctxt)
    {
        if (_activeModule == null) return;
        if (_noInputModules.HasFlag(_activeModule.Data.ModuleName)) return;
        ModuleKeybindData data = _activeModule.Data;
        
        // Key to press
        if (data.KeyToPress.keybind == keybind)
        {
            if (data.KeyToPress.released) _activeModule.OnExit();
        }
    }
}