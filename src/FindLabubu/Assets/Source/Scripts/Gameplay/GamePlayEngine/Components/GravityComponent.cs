using System;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.GamePlayEngine.Mechanics;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.GamePlayEngine.Components
{
  [Serializable]
  public class GravityComponent
  {
    [SerializeField, Min(0)] private float _terminalVelocity = 53f;
    [SerializeField, Min(0)] private float _fallTimeout = 0.15f;
    [SerializeField] private ObservableValue<float> _gravity = new(15f);
    [SerializeField] private ObservableValue<bool> _isFalling;
    
    [Bind(CharacterAPI.VerticalVelocity)]
    [SerializeField] private ObservableValue<float> _verticalVelocity = new();
    
    private GravityMechanics _gravityMechanics;
    public IObservableValue<float> Gravity => _gravity;
    public ObservableValue<float> VerticalVelocity => _verticalVelocity;
    public IObservableValue<bool> IsFalling => _isFalling;

    public void Compose(IObservableValue<bool> isGrounded) => 
      _gravityMechanics = new GravityMechanics(isGrounded, _isFalling, _verticalVelocity, _gravity, _terminalVelocity, _fallTimeout);

    public void Update() => _gravityMechanics.Update();
  }
}