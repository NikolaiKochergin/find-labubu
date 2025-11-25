using System;
using Sirenix.OdinInspector;
using Source.Scripts.Common;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Bonuses
{
  [Serializable]
  public abstract class BonusBase
  {
    [SerializeField] private float _effectDuration;
    [SerializeField] private float _cooldown;
    [SerializeField] private ObservableValue<BonusState> _state = new();
    [SerializeField] private ObservableValue<float> _timer = new();

    public float EffectDuration => _effectDuration;
    public float Cooldown => _cooldown;
    public IObservableValue<BonusState> State => _state;
    public IObservableValue<float> Timer => _timer;

    public void Apply()
    {
      if(_state.Value != BonusState.Ready)
        return;

      _state.Value = BonusState.Active;
      _timer.Value = _effectDuration;
    }

    public void Tick()
    {
      switch (_state.Value)
      {
        case BonusState.Ready:
          break;
        case BonusState.Active:
          _timer.Value -= Time.deltaTime;
          if (_timer.Value <= 0)
            StartCooldown();
          break;
        case BonusState.Cooldown:
          _timer.Value -= Time.deltaTime;
          if (_timer.Value <= 0)
            Reset();
          break;
      }
    }

    [Button]
    public void Reset()
    {
      _state.Value = BonusState.Ready;
      _timer.Value = 0;
    }

    private void StartCooldown()
    {
      _state.Value = BonusState.Cooldown;
      _timer.Value = _cooldown;
    }
  }
  
  public enum BonusState
  {
    Ready,
    Active,
    Cooldown
  }
}