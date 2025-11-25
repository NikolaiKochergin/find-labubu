using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class CharacterLookComponent : IDisposable
  {
    [Header("References")]
    [SerializeField] public Transform _lookTransform;
    
    [Header("Settings")]
    [SerializeField, Range(0, 5)] private float _sensitivity = 0.18f;
    [SerializeField] private float _threshold = 0.01f;
    [SerializeField] private float _topClamp = 70.0f;
    [SerializeField] private float _bottomClamp = -30.0f;
    [SerializeField] private float _cameraTargetYaw;
    [SerializeField] private float _cameraTargetPitch;

    [Bind(CharacterAPI.LookDirectionDelta)]
    private ObservableValue<Vector2> _lookDelta = new(Vector2.zero);
    
    private IObservableValue<float> _externalRotation;
    private Vector3 _targetPosition;

    public void Compose(IObservableValue<float> externalRotation)
    {
      _externalRotation = externalRotation;
      _targetPosition = _lookTransform.localPosition;
      _lookDelta.ValueChanged += OnLookDeltaChanged;
    }
    
    public void Dispose() => 
      _lookDelta.ValueChanged -= OnLookDeltaChanged;

    public void Warp(Quaternion with)
    {
      _lookTransform.localPosition = _targetPosition;
      _lookTransform.rotation = with;
      _cameraTargetYaw = with.eulerAngles.y;
    }

    public void LateUpdate()
    {
      _cameraTargetYaw += _externalRotation.Value;
      CameraRotation();
    }

    private void CameraRotation()
    {
      _cameraTargetYaw = ClampAngle(_cameraTargetYaw, float.MinValue, float.MaxValue);
      _cameraTargetPitch = ClampAngle(_cameraTargetPitch, _bottomClamp, _topClamp);
      _lookTransform.rotation = Quaternion.Euler(_cameraTargetPitch, _cameraTargetYaw, 0.0f);
    }

    private float ClampAngle(float angle, float minValue, float maxValue)
    {
      angle %= 360f;
      return Mathf.Clamp(angle, minValue, maxValue);
    }

    private void OnLookDeltaChanged(Vector2 value)
    {
      if (value.sqrMagnitude < _threshold) return;
      _cameraTargetYaw += value.x * _sensitivity;
      _cameraTargetPitch += value.y * _sensitivity;
    }
  }
}