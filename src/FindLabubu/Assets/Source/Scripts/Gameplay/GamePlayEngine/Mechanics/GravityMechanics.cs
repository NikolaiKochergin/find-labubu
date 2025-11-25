using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Mechanics
{
  public class GravityMechanics
  {
    private readonly IObservableValue<bool> _isGrounded;
    private readonly ObservableValue<bool> _isFalling;
    private readonly ObservableValue<float> _verticalVelocity;
    private readonly IObservableValue<float> _gravity;
    private readonly float _terminalVelocity;
    private readonly float _fallTimeout;
    
    private float _fallTimeoutDelta;

    public GravityMechanics(
      IObservableValue<bool> isGrounded, 
      ObservableValue<bool> isFalling,
      ObservableValue<float> verticalVelocity,
      IObservableValue<float> gravity, 
      float terminalVelocity,
      float fallTimeout)
    {
      _isGrounded = isGrounded;
      _isFalling = isFalling;
      _verticalVelocity = verticalVelocity;
      _gravity = gravity;
      _terminalVelocity = terminalVelocity;
      _fallTimeout = fallTimeout;
    }

    public void Update()
    {
      if (_isGrounded.Value)
        HandleGroundedState();
      else
        HandleAirborneState();
    }
    
    private void HandleGroundedState()
    {
      _isFalling.Value = false;
      _fallTimeoutDelta = _fallTimeout;

      if (_verticalVelocity.Value <= 0f)
        _verticalVelocity.Value = -2f;
    }

    private void HandleAirborneState()
    {
      if (_fallTimeoutDelta > 0f)
        _fallTimeoutDelta -= Time.deltaTime;
      else
        _isFalling.Value = true;
      
      if (_verticalVelocity.Value < -_terminalVelocity)
        return;

      _verticalVelocity.Value -= _gravity.Value * Time.deltaTime;
    }
  }
}