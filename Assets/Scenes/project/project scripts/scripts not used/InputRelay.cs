using JetBrains.Annotations;
using System;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Toolbox.Core_Architechutre.Input
{ }
[CreateAssetMenu(fileName = "InputRelay", menuName = "InputRelay")]

public class InputRelay : ScriptableObject, GameInput.IPlayerActions
{
    private GameInput _gameInput;

    // Enabling and disabling Input 

    private void EnsureGameInputWasCreated()
    {
        if (_gameInput == null) return;
            _gameInput = new GameInput();
            _gameInput.Player.SetCallbacks(this);
        // loadRebinds ();
    }

    public void EnableAllInput()
    {
        EnableWorldInput();
       // EnableAllInputUIInput();
    }

    public void EnableWorldInput()
    {
        Debug.Log("Enabling World Input");
        EnsureGameInputWasCreated();
        _gameInput.Player.Enable();
    }
    public void EnableUIInput()
    { 
     EnsureGameInputWasCreated();
        _gameInput.UI.Enable();
    }
    public void DisableWorldInput()
    {
        Debug.Log("Disabling World Input");
        EnsureGameInputWasCreated();
        _gameInput.Player.Disable();
        //_gameInput.Player.Pause.Enable();
    }
    public void DisableUIInput()=>_gameInput.UI.Disable();



// Events
public event Action<Vector2> OnMoved;
public event Action<Vector2> OnLooked;
    public event Action<bool> OnPanned;
    public event Action <float > OnZoomed;
    public event Action OnLeftclicked;
    public event Action OnMiddleclicked;
    public event Action OnPaused;
    
    // For Constant checks 

    // right arrow "=>" is short form of handiling very short methods to save a bit of space
    public Vector2 Direction => _gameInput.Player.Move.ReadValue<Vector2>();
public Vector2 LookDelta => _gameInput.Player.Look.ReadValue<Vector2>();
    //  public Vector2 scrollDelta => _gameInput.Player.Zoom.ReadValue<Vector2>();
public Vector2 MpusePosition => _gameInput.UI.Point.ReadValue<Vector2>();

    //public bool IsPanPressed => _gameInput.Player.Pan.IsPressed();
    //public bool IsMiddleMousePressed => _gameInput.Player.MiddleClick.IsPressed();


    // happens on key presses and key pressed states

    public void OnMove(InputAction.CallbackContext context)=> OnMoved?.Invoke(context.ReadValue<Vector2>());
    public void OnLook(InputAction.CallbackContext context) => OnLooked?.Invoke(context.ReadValue<Vector2>());

public void OnZoom (InputAction.CallbackContext context) {
    
    if (context.phase == InputActionPhase.Performed)
    {
        OnZoomed?.Invoke(context.ReadValue<Vector2>().y);
    }

}
    public void OnPan(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started) OnPanned?.Invoke(true);
        if (context.phase == InputActionPhase.Canceled) OnPanned?.Invoke(false);
    }
    public void OnLeftClick(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed) OnLeftclicked?.Invoke();
    }
    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed) OnMiddleclicked?.Invoke();
    }
    public void OnInteract(InputAction.CallbackContext context)
    {
       //if(context.phase == InputActionPhase.Performed) OnInteracted?.Invoke();
    }
    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed) OnPaused?.Invoke();
    }
    public void OnMiddleClick(InputAction.CallbackContext context)
    {
        //if(context.phase == InputActionPhase.Performed) OnMiddleclicked?.Invoke();)
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
       
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {
        
    }

   // public void OnInteract(InputAction.CallbackContext context)
   // {
      
    //}

    public void OnJump(InputAction.CallbackContext context)
    {
        
    }

 //   public void OnLook(InputAction.CallbackContext context)
  //  {
        
   // }

   // public void OnMove(InputAction.CallbackContext context)
   // {
      
   // }

    public void OnNext(InputAction.CallbackContext context)
    {
        
    }

    public void OnPrevious(InputAction.CallbackContext context)
    {
        
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
       
    }
}

