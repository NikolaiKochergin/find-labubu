using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.GamePlayEngine.Mechanics;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class JumpComponent
  {
    [Bind(CharacterAPI.JumpHeight)]
    [SerializeField] private ObservableValue<float> _jumpHeight = new(1.2f);
    [SerializeField] private ObservableValue<bool> _isJumping;
    [SerializeField, Range(0, 1)] private float _jumpTimeout = 0.3f;
    
    [Bind(CharacterAPI.Jump)]
    [SerializeField] private ObservableAction _jumpAction;
    
    private CharacterJumpMechanics _jumpMechanics;
    
    public IObservableValue<bool> IsJumping => _isJumping;

    public void Compose(
      IObservableValue<bool> isGrounded, 
      IObservableValue<float> gravity,
      ObservableValue<float> verticalVelocity)
    {
      _jumpMechanics = new CharacterJumpMechanics(isGrounded, gravity, verticalVelocity, _isJumping, _jumpHeight, _jumpTimeout);
      _jumpAction.Value = _jumpMechanics.RequestJump;
    }

    public void Update() => _jumpMechanics.Update();
  }
}