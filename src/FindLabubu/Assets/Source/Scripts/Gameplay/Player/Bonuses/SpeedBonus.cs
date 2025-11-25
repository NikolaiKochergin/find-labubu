using System;
using Reflex.Attributes;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Bonuses
{
  [Serializable]
  public sealed class SpeedBonus : BonusBase, IDisposable
  {
    [SerializeField] private float _bonusSpeed;
    
    private ObservableValue<float> _playerMaxSpeed;
    private float _defaultMaxSpeed;

    [Inject]
    public void Setup(PlayerCharacter player)
    {
      _playerMaxSpeed = player.Character.GetObservable<float>(CharacterAPI.MaxSpeed);
      _defaultMaxSpeed = _playerMaxSpeed.Value;

      State.ValueChanged += OnStateChanged;
    }

    public void Dispose() => 
      State.ValueChanged -= OnStateChanged;

    private void OnStateChanged(BonusState bonusState) =>
      _playerMaxSpeed.Value = bonusState == BonusState.Active
        ? _bonusSpeed
        : _defaultMaxSpeed;
  }
}