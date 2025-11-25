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
  public class JumpBonus : BonusBase, IDisposable
  {
    [SerializeField] private float _jumpHeightBonus;
    
    private ObservableValue<float> _jumpHeight;
    private float _defaultJumpHeight;

    [Inject]
    public void Setup(PlayerCharacter player)
    {
      _jumpHeight = player.Character.GetObservable<float>(CharacterAPI.JumpHeight);
      _defaultJumpHeight = _jumpHeight.Value;

      State.ValueChanged += OnStateChanged;
    }

    public void Dispose() => 
      State.ValueChanged -= OnStateChanged;

    private void OnStateChanged(BonusState bonusState) =>
      _jumpHeight.Value = bonusState == BonusState.Active
        ? _jumpHeightBonus
        : _defaultJumpHeight;
  }
}