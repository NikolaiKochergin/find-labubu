using System;
using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class GroundCheckComponent
  {
    [SerializeField] private Transform _target;
    [SerializeField] private float _groundedOffset;
    [SerializeField, Min(0)] private float _checkRadius;
    [SerializeField] private LayerMask _groundLayers;
    [SerializeField] private ObservableValue<bool> _isGrounded;

    public IObservableValue<bool> IsGrounded => _isGrounded;

    public void Update() =>
      _isGrounded.Value = Physics.CheckSphere(
        _target.position + _target.up * _groundedOffset,
        _checkRadius,
        _groundLayers.value,
        QueryTriggerInteraction.Ignore);
  }
}