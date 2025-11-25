using System;
using Source.Scripts.Gameplay.Player.Bonuses;
using Source.Scripts.Infrastructure.Services.Ads;
using Source.Scripts.Infrastructure.Services.Analytics;
using Source.Scripts.UI.Extensions;
using UnityEngine.Scripting;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  [Preserve]
  public class SpeedBonusButtonPresenter
  {
    private BonusButton _bonusButton;
    private readonly SpeedBonus _bonus;
    private readonly IAdsService _ads;

    public SpeedBonusButtonPresenter(BonusManager manager, IAdsService ads)
    {
      _ads = ads;
      _bonus = manager.GetBonus<SpeedBonus>();
    }

    public void Setup(BonusButton speedBonusButton) => 
      _bonusButton = speedBonusButton;

    public void Enable()
    {
      OnStateChanged(_bonus.State.Value);
      _bonusButton.Button.AddListener(OnBonusButtonClick);
      _bonus.Timer.ValueChanged += OnTimerChanged;
      _bonus.State.ValueChanged += OnStateChanged;
    }

    public void Disable()
    {
      _bonusButton.Button.RemoveListener(OnBonusButtonClick);
      _bonus.Timer.ValueChanged -= OnTimerChanged;
      _bonus.State.ValueChanged -= OnStateChanged;
    }

    private void OnStateChanged(BonusState currentState)
    {
      switch (currentState)
      {
        case BonusState.Ready:
          _bonusButton.Button.interactable = true;
          _bonusButton.OnReady?.Invoke();
          break;
        case BonusState.Active:
          _bonusButton.Button.interactable = false;
          _bonusButton.OnActivate?.Invoke();
          break;
        case BonusState.Cooldown:
          _bonusButton.Button.interactable = true;
          _bonusButton.OnCooldown?.Invoke();
          break;
      }
    }

    private void OnBonusButtonClick()
    {
      if (_bonus.State.Value == BonusState.Cooldown)
      {
        _ads.ShowRewardedAd(AnalyticNames.SpeedReward,
          onClosed: isRewarded =>
          {
            if(!isRewarded)
              return;
            
            _bonus.Reset();
            _bonus.Apply();
          });
        
        return;
      }
      
      _bonus.Apply();
    }

    private void OnTimerChanged(float seconds)
    {
      // TimeSpan span = TimeSpan.FromSeconds(seconds);
      _bonusButton.TimerText.text = $"{(int)seconds}";

      switch (_bonus.State.Value)
      {
        case BonusState.Active:
          _bonusButton.RadialSlider.fillAmount = seconds / _bonus.EffectDuration;
          break;
        case BonusState.Cooldown:
          _bonusButton.RadialSlider.fillAmount = (_bonus.Cooldown - seconds) / _bonus.Cooldown;
          break;
      }
    }
  }
}