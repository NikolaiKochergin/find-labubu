using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Infrastructure.Services.Analytics;
using Source.Scripts.Infrastructure.Services.RemoteConfiguration.Service;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.Ads
{
  public class EditorAdsService : IAdsService
  {
    public static float InterstitialTimeout { get; private set; } = 200f;
    
    private readonly IAnalyticService _analytics;
    
    private float _nextInterstitialAdTime = InterstitialTimeout;

    public EditorAdsService(IAnalyticService analytics) => 
      _analytics = analytics;

    public float InterstitialAdRemainTime=> Mathf.Max(0f, _nextInterstitialAdTime - Time.time);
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
      
      ShowInterstitialAdMockup(
          onCloseCallback: wasShown =>
          {
            _analytics.SendEvent(wasShown ? AnalyticNames.InterstitialAdShown : AnalyticNames.InterstitialAdNotShown);
            onClosed?.Invoke();
          })
        .Forget();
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
      
      ShowRewardedAdMockup(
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
          })
        .Forget();
    }

    public void SetAdEnable(bool value) => 
      IsAdEnabled = value;

    public void SetStickyAdEnable(bool value) => 
      Debug.Log($"Sticky ad is enabled: {value}");

    private static async UniTaskVoid ShowInterstitialAdMockup(Action onOpenCallback = null, Action<bool> onCloseCallback = null)
    {
      onOpenCallback?.Invoke();
      await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
      onCloseCallback?.Invoke(true);
    }
    
    private static async UniTaskVoid ShowRewardedAdMockup(Action onOpenCallback = null, Action onRewardedCallback = null, Action onCloseCallback = null)
    {
      onOpenCallback?.Invoke();
      await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
      onRewardedCallback?.Invoke();
      await UniTask.Delay(TimeSpan.FromSeconds(0.5f));
      onCloseCallback?.Invoke();
    }
  }
}