using System;
using Source.Scripts.Infrastructure.Services.Analytics;
using Source.Scripts.Infrastructure.Services.RemoteConfiguration.Service;
using UnityEngine;
using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Services.Ads
{
  public class YandexAdsService : IAdsService
  {
    public static float InterstitialTimeout { get; private set; } = 90f;
    
    private readonly IAnalyticService _analytics;
    
    private float _nextInterstitialAdTime = InterstitialTimeout;

    public YandexAdsService(IAnalyticService analytics) => 
      _analytics = analytics;

    public float InterstitialAdRemainTime => Mathf.Max(0f, _nextInterstitialAdTime - Time.time);
    public bool IsAdEnabled { get; private set; } = true;

    public void SetInterstitialTimeout(float timeout)
    {
      InterstitialTimeout = timeout > 0 ? timeout : InterstitialTimeout;
      _nextInterstitialAdTime = InterstitialTimeout;
      
    }

    public void ShowInterstitialAd(Action onClosed = null)
    {
      if (!IsAdEnabled)
      {
        onClosed?.Invoke();
        _analytics.SendEvent(AnalyticNames.InterstitialAdShown);
        return;
      }

      _nextInterstitialAdTime = Time.time + InterstitialTimeout;
      
      InterstitialAd.Show(
        wasShownOnCloseCallback: wasShown =>
        {
          _analytics.SendEvent(wasShown ? AnalyticNames.InterstitialAdShown : AnalyticNames.InterstitialAdNotShown);
          onClosed?.Invoke();
        });
    }

    public void ShowRewardedAd(string placement, Action onRewarded = null, Action<bool> onClosed = null)
    {
      bool isRewarded = false;
      
      if (!IsAdEnabled)
      {
        onRewarded?.Invoke();
        onClosed?.Invoke(true);
        _analytics.SendEvent(placement);
        return;
      }
      
      RewardedAd.Show(
        onRewardedCallback: () =>
        {
          isRewarded = true;
          onRewarded?.Invoke();
        },
        onCloseCallback: () =>
        {
          if (isRewarded)
          {
            _nextInterstitialAdTime = Time.time + InterstitialTimeout;
            _analytics.SendEvent(placement);
          }
          
          onClosed?.Invoke(isRewarded);
        });
    }

    public void SetAdEnable(bool value) => 
      IsAdEnabled = value;

    public void SetStickyAdEnable(bool value)
    {
      if(value)
        StickyAd.Show();
      else
        StickyAd.Hide();
    }
  }
}