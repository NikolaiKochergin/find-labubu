using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.GamePlayEngine.Mechanics;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class CharacterMoveComponent
  {
    [Header("References")] 
    [SerializeField] private CharacterController _controller;
    [SerializeField] private Transform _lookTransform;

    [Header("Settings")]
    [Bind(CharacterAPI.MaxSpeed)]
    [SerializeField] private ObservableValue<float> _maxSpeed = new(3.0f);
    [SerializeField, Min(0)] private float _speedSmoothOffset = 0.1f;
    [SerializeField, Min(0)] private float _speedChangeRate = 10.0f;

    [Header("Current Values")] 
    [SerializeField] private ObservableValue<bool> _isEnabled = new(true);
    [SerializeField] private ObservableValue<Vector2> _direction;
    [SerializeField] private ObservableValue<float> _horizontalVelocity;
    [SerializeField] private ObservableValue<float> _targetRotation;
    

    [Bind(CharacterAPI.MoveDirection)]
    private ObservableValue<Vector2> _inputMoveDirection = new(Vector2.zero);
    
    [Bind(CharacterAPI.ExternalMotion)]
    private ObservableValue<Vector3> _externalMotion = new (Vector3.zero);
    
    [Bind(CharacterAPI.ExternalRotation)]
    private ObservableValue<float> _externalRotation = new();

    private CharacterControllerMoveMechanics _moveMechanics;
    
    public IObservableValue<float> HorizontalVelocity => _horizontalVelocity;
    public IObservableValue<float> TargetRotation => _targetRotation;
    public IObservableValue<float> ExternalRotation => _externalRotation;

    public void Compose(IObservableValue<float> verticalVelocity)
    {
      _moveMechanics = new CharacterControllerMoveMechanics(
        _controller,
        _isEnabled,
        _direction,
        _horizontalVelocity,
        verticalVelocity,
        _externalMotion);
    }

    public void Update()
    {
      if (!_isEnabled.Value)
        return;
      
      UpdateSmoothedSpeed();
      UpdateMoveDirection();
      _moveMechanics.Update();
      
      _externalMotion.Value = Vector3.zero;
      _externalRotation.Value = 0f;
    }
    
    public void Warp(Vector3 to, Quaternion with)
    {
      _controller.enabled = false;
      
      _controller.transform.position = to;
      _controller.transform.rotation = with;
      _targetRotation.Value = with.eulerAngles.y;
      
      _controller.enabled = true;
    }

    private void UpdateSmoothedSpeed()
    {
      Vector2 input = _inputMoveDirection.Value;
      float current = _horizontalVelocity.Value;
      float target = input == Vector2.zero ? 0f : _maxSpeed.Value * input.magnitude;
      float speed = Mathf.Abs(current - target) > _speedSmoothOffset
        ? Mathf.Lerp(current, target, _speedChangeRate * Time.deltaTime)
        : target;

      _horizontalVelocity.Value = RoundTo3Decimals(speed);
    }

    private void UpdateMoveDirection()
    {
      Vector2 input = _inputMoveDirection.Value;
      
      if (input != Vector2.zero) 
        _targetRotation.Value = GetWorldRotationFromInput(input);

      _targetRotation.Value += _externalRotation.Value;

      SetDirectionByTargetRotation();
    }

    private void SetDirectionByTargetRotation()
    {
      Quaternion rotation = Quaternion.Euler(0f, _targetRotation.Value, 0f);
      Vector3 forward = rotation * Vector3.forward;
      _direction.Value = new Vector2(forward.x, forward.z);
    }

    private float GetWorldRotationFromInput(Vector2 input)
    {
      input = input.normalized;
      return Mathf.Atan2(input.x, input.y) * Mathf.Rad2Deg + _lookTransform.eulerAngles.y;
    }

    private static float RoundTo3Decimals(float value) =>
      Mathf.Round(value * 1000f) / 1000f;
  }
}