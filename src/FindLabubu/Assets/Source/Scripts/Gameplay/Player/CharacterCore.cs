using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.GamePlayEngine.Components;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player
{
  [Serializable]
  public class CharacterCore
  {
    [SerializeField] private CharacterMoveComponent _moveComponent;
    [SerializeField] private CharacterRotationComponent _rotationComponent;
    [SerializeField] private GroundCheckComponent _groundCheckComponent;
    [SerializeField] private GravityComponent _gravityComponent;
    [SerializeField] private JumpComponent _jumpComponent;
    [SerializeField] private CharacterLookComponent _lookComponent;

    [Bind(CharacterAPI.Warp)]
    [SerializeField] private ObservableAction<Vector3, Quaternion> _warpAction;

    public IObservableValue<bool> IsGrounded => _groundCheckComponent.IsGrounded;
    public IObservableValue<bool> IsJumping => _jumpComponent.IsJumping;
    public IObservableValue<bool> IsFalling => _gravityComponent.IsFalling;
    public IObservableValue<float> HorizontalVelocity => _moveComponent.HorizontalVelocity;

    public void Compose()
    {
      _gravityComponent.Compose(_groundCheckComponent.IsGrounded);
      _jumpComponent.Compose(_groundCheckComponent.IsGrounded, _gravityComponent.Gravity, _gravityComponent.VerticalVelocity);
      _moveComponent.Compose(_gravityComponent.VerticalVelocity);
      _rotationComponent.Compose(_moveComponent.TargetRotation);
      _lookComponent.Compose(_moveComponent.ExternalRotation);
      _warpAction.Value = Warp;
    }
    
    public void Update()
    {
      _groundCheckComponent.Update();
      _jumpComponent.Update();
      _gravityComponent.Update();
      _moveComponent.Update();
      _rotationComponent.Update();
    }

    public void LateUpdate() => 
      _lookComponent.LateUpdate();

    private void Warp(Vector3 to, Quaternion with)
    {
      _moveComponent.Warp(to, with);
      _lookComponent.Warp(with);
    }
  }
}