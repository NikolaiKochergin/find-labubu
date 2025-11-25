using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Mechanics
{
  public class CharacterRotationMechanics
  {
    private readonly Transform _target;
    private readonly IObservableValue<float> _targetRotation;
    private readonly float _rotationSmoothTime;
    private float _rotationVelocity;

    public CharacterRotationMechanics(Transform target,
      IObservableValue<float> targetRotation,
      float rotationSmoothTime)
    {
      _target = target;
      _targetRotation = targetRotation;
      _rotationSmoothTime = rotationSmoothTime;
    }
    
    public void Update()
    {
      float rotation = Mathf.SmoothDampAngle(_target.rotation.eulerAngles.y, _targetRotation.Value, ref _rotationVelocity,
        _rotationSmoothTime);
      
      _target.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
    }
  }
}