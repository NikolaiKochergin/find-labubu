using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Mechanics
{
  public class CharacterJumpMechanics
  {
    private readonly IObservableValue<bool> _isGrounded;
    private readonly IObservableValue<float> _gravity;
    private readonly ObservableValue<float> _verticalVelocity;
    private readonly ObservableValue<bool> _isJumping;
    private readonly IObservableValue<float> _jumpHeight;
    private readonly float _jumpTimeout;

    private float _jumpTimeoutDelta;

    public CharacterJumpMechanics(
      IObservableValue<bool> isGrounded,
      IObservableValue<float> gravity,
      ObservableValue<float> verticalVelocity,
      ObservableValue<bool> isJumping,
      IObservableValue<float> jumpHeight,
      float jumpTimeout)
    {
      _isGrounded = isGrounded;
      _gravity = gravity;
      _verticalVelocity = verticalVelocity;
      _isJumping = isJumping;
      _jumpHeight = jumpHeight;
      _jumpTimeout = jumpTimeout;
    }

    public void Update()
    {
      if (_isGrounded.Value)
        HandleGroundedState();
      else
        HandleAirborneState();
    }

    public void RequestJump()
    {
      if (_isGrounded.Value)
        _isJumping.Value = true;
    }

    private void HandleGroundedState()
    {
      if (_isJumping.Value && _jumpTimeoutDelta <= 0f)
        _verticalVelocity.Value = Mathf.Sqrt(_jumpHeight.Value * 2f * _gravity.Value);

      if (_jumpTimeoutDelta > 0f)
        _jumpTimeoutDelta -= Time.deltaTime;
    }

    private void HandleAirborneState()
    {
      _jumpTimeoutDelta = _jumpTimeout;
      _isJumping.Value = false;
    }
  }
}