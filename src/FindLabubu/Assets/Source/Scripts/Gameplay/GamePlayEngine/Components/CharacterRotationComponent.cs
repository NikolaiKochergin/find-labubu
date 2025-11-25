using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.GamePlayEngine.Mechanics;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class CharacterRotationComponent
  {
    [SerializeField] private Transform _target;
    [SerializeField][Range(0.0f, 0.3f)] private float _rotationSmoothTime = 0.12f;
    
    private CharacterRotationMechanics _rotationMechanics;
    
    public void Compose(IObservableValue<float> targetRotation) => 
      _rotationMechanics = new CharacterRotationMechanics(_target, targetRotation, _rotationSmoothTime);

    public void Update() => 
      _rotationMechanics.Update();
  }
}