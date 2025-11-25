using System;
using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class CharacterGravityComponent
  {
    [Header("Settings")] 
    [SerializeField, Min(0)] private float _gravity = 15.0f;
    [SerializeField, Min(0)] private float _jumpHeight = 1.2f;
    [SerializeField, Min(0)] private float _fallTimeout = 0.15f;
    [SerializeField, Min(0)] private float _jumpTimeout = 0.3f;
    [SerializeField, Min(0)] private float _terminalVelocity = 53.0f;
    
    [SerializeField] private ObservableValue<float> _verticalVelocity;
    [SerializeField] private ObservableValue<bool> _isJumping;
    
    private IObservableValue<bool> _isGrounded;
    private float _fallTimeoutDelta;
    private float _jumpTimeoutDelta;

    public IObservableValue<float> VerticalVelocity => _verticalVelocity;

    public void Compose(IObservableValue<bool> isGrounded)
    {
      _isGrounded = isGrounded;
    }

    public void SetJump()
    {
      if(_isGrounded.Value)
        _isJumping.Value = true;
    }

    public void Update()
    {
      if (_isGrounded.Value)
        HandleGroundedState();
      else
        HandleAirborneState();

      ApplyGravity();
    }

    private void HandleGroundedState()
    {
      _fallTimeoutDelta = _fallTimeout;

      if (_verticalVelocity.Value < 0f)
        _verticalVelocity.Value = -2f;

      if (_isJumping.Value && _jumpTimeoutDelta <= 0f)
        _verticalVelocity.Value = Mathf.Sqrt(_jumpHeight * 2f * _gravity);

      if (_jumpTimeoutDelta > 0f)
        _jumpTimeoutDelta -= Time.deltaTime;
    }

    private void HandleAirborneState()
    {
      _jumpTimeoutDelta = _jumpTimeout;

      if (_fallTimeoutDelta > 0f)
        _fallTimeoutDelta -= Time.deltaTime;

      _isJumping.Value = false;
    }

    private void ApplyGravity()
    {
      if (_verticalVelocity.Value >= _terminalVelocity)
        return;

      _verticalVelocity.Value -= _gravity * Time.deltaTime;
    }
  }
}