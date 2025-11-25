using System;
using Reflex.Attributes;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Input.Service;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player
{
  public class PlayerInput :  MonoBehaviour
  {
    [SerializeField] private Character _character;
    
    private IInputService _input;
    private ObservableValue<Vector2> _moveDirection;
    private ObservableValue<Vector2> _lookDirection;
    private ObservableValue<Action> _jumpAction;

    [Inject]
    private void Construct(IInputService input) => 
      _input = input;

    private void Awake()
    {
      _moveDirection = _character.GetObservable<Vector2>(CharacterAPI.MoveDirection);
      _lookDirection = _character.GetObservable<Vector2>(CharacterAPI.LookDirectionDelta);
      _jumpAction = _character.GetObservable<Action>(CharacterAPI.Jump);
    }

    private void OnEnable()
    {
      _input.JumpPressed += OnJumpPressed;
      _input.EnablePlayerInput();
    }

    private void OnDisable()
    {
      _input.DisablePlayerInput();
      _input.JumpPressed -= OnJumpPressed;
    }

    private void Update()
    {
      _lookDirection.Value = _input.LookDirection;
      _moveDirection.Value = _input.MoveDirection;
    }

    private void OnJumpPressed() => 
      _jumpAction.Value?.Invoke();
  }
}