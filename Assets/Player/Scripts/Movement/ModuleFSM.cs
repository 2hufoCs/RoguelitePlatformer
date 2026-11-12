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
    void Update()
    {
        Debug.Log("start of update: " + _rb.linearVelocityX);

        
        _activeModule?.OnUpdate();
        //if (_activeData != null && _activeData.KeyToPress.held) _activeModule?.OnKeyHeld(_activeData);
        
        string activeModuleName = nameof(_activeModule);
        TransitionsWithoutInput();
        
        // Look through all inputs in input buffer controller, in order
        foreach (InputBuffer buffer in InputBufferController.BufferList)
        {
            ModuleKeybindData data = buffer.Data;
            CheckTransitions(data);
            
            // After all transitions have been checked, if new active module, stop looking through buffer list
            buffer.Timer -= Time.deltaTime;
            if (nameof(_activeModule) == activeModuleName)
            {
                InputBufferController.Remove(data);
                break;
            }
        }
        
        Debug.Log("end of update: " + _rb.linearVelocityX);
    }

    private void LateUpdate()
    {
        Debug.Log("in late update: " + _rb.linearVelocityX);
    }

    void CheckTransitions(ModuleKeybindData data)
    {
        if (data.ModuleName == ModuleNames.MoveGround && IsInterruptibleActive()) // Interruptible to walk
            SwitchModule(new MoveGround(this, data)); 
        if (data.ModuleName == ModuleNames.Jump && PlayerStates.Instance.IsGrounded) // Any to jump
            SwitchModule(new Jump(this, data));
    }

    void TransitionsWithoutInput()
    {
        if (IsModuleActive(ModuleNames.FrictionGround) && !PlayerStates.Instance.IsGrounded) // Friction ground to air
            SwitchModule(new FrictionAir(this));        
        if (IsModuleActive(ModuleNames.FrictionAir) && PlayerStates.Instance.IsGrounded) // Friction air to ground
            SwitchModule(new FrictionGround(this));
        
        if (IsModuleActive(ModuleNames.Idle) && Mathf.Abs(_rb.linearVelocityX) > .01f) // Idle to friction
        {
            if (PlayerStates.Instance.IsGrounded) SwitchModule(new FrictionGround(this)); // Idle to friction ground
            else SwitchModule(new FrictionAir(this)); // Idle to friction air
        }
        
        if (IsModuleActive(ModuleNames.FrictionGround) && Mathf.Abs(_rb.linearVelocityX) < .01f) // Friction ground to idle
            SwitchModule(new Idle(this));
    }
    
    void SwitchModule(Module module)
    {
        Debug.Log($"switching module to {module}, vel is {_rb.linearVelocityX}");
        
        // Already active module, just update data
        if (_activeModule != null && _activeModule.GetType() == module.GetType())
        {
            Debug.Log("already active module");
            return;
        }
        
        
        
        //_activeModule?.OnExit();
        _activeModule = module;
        
        // Debug.Log("switching to new module: " + module);

        _activeModule.OnExitModule += () => SwitchModule(new Idle(this));
        _activeModule.OnEnter();
    }

    bool IsDataActive(ModuleKeybindData data) => _activeModule.Data.ModuleName == data.ModuleName;

    bool IsModuleActive(ModuleNames module) => _activeModule.Data.ModuleName == module;
    
    bool IsInterruptibleActive() => _interruptibleModules.HasFlag(_activeModule.Data.ModuleName);

    // void ExitToDefaultModule()
    // {
    //     Debug.Log("exited module, vel: " + _rb.linearVelocityX);
    //     if (Mathf.Abs(_rb.linearVelocityX) < .1f)
    //     {
    //         SwitchModule(new Idle(this));
    //         return;
    //     }
    //
    //     if (PlayerStates.Instance.IsGrounded) SwitchModule(new FrictionGround(this));
    //     else SwitchModule(new FrictionAir(this));
    // }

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
        
        // Keys to hold
        if (data.KeyToPress.keybind == Keybind.Nothing)
        {
            foreach (KeybindContext keyToHold in data.KeysToHold)
            {
                if (keyToHold.keybind == keybind && keyToHold.released)
                {
                    Debug.Log("just canceled horizontal????");
                    _activeModule.OnExit();
                    break;
                }
            }
        }
    }
}