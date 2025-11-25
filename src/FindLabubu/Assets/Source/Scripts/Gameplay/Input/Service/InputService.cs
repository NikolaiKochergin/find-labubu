using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Gameplay.Input.Behaviours;
using Source.Scripts.Gameplay.Input.Loaders;
using UnityEngine;
using UnityEngine.InputSystem;
using VervePlace.YandexGames;
using Joystick = UnityEngine.InputSystem.Joystick;
using TouchPhase = UnityEngine.TouchPhase;

namespace Source.Scripts.Gameplay.Input.Service
{
  public class InputService : IInputService
  {
    private readonly IUIInputLoader _uiLoader;
    private readonly InputSystem_Actions _inputActions;

    private UIInput _uiInput;

    public InputService(IUIInputLoader uiLoader, InputSystem_Actions inputActions)
    {
      _uiLoader = uiLoader;
      _inputActions = inputActions;
    }

    public Vector2 MoveDirection => _uiInput != null && _uiInput.Joystick.Direction != Vector2.zero
      ? _uiInput.Joystick.Direction
      : _inputActions.Player.Move.ReadValue<Vector2>();

    public Vector2 LookDirection => (_uiInput != null && _uiInput.TouchLookInput.IsPerform)
      ? _uiInput.TouchLookInput.Delta
      : _inputActions.Player.Look.ReadValue<Vector2>();

    public event Action JumpPressed;
    
    public async UniTaskVoid EnablePlayerInput()
    {
      if(_inputActions.Player.enabled)
        return;
      
      _inputActions.Player.Enable();
      _inputActions.Player.Jump.performed += OnJump;
      _uiInput = await _uiLoader.LoadAsync();
      _uiInput.JumpButton.onClick.AddListener(() => JumpPressed?.Invoke());

#if !UNITY_EDITOR
      if (YandexGamesSDK.DeviceInfo.isDesktop)
#else
      if(false)
#endif
      {
        _uiInput.Joystick.gameObject.SetActive(false);
        _uiInput.JumpButton.gameObject.SetActive(false);
      }
      else
      {
        _uiInput.TutorialPCInfo.SetActive(false);
      }
    }

    public void DisablePlayerInput()
    {
      if(!_inputActions.Player.enabled)
        return;
      
      _inputActions.Player.Disable();
      _inputActions.Player.Jump.performed -= OnJump;
      _uiLoader.Unload();
      _uiInput = null;
    }

    private void OnJump(InputAction.CallbackContext _) =>
      JumpPressed?.Invoke();
  }
}