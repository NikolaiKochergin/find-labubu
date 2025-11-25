using System;

namespace Source.Scripts.Infrastructure.Services.Ads
{
  public interface IAdsService
  {
    bool IsAdEnabled { get; }
    float InterstitialAdRemainTime { get; }
    static float InterstitialTimeout { get; }
    void ShowInterstitialAd(Action onClosed = null);
    void ShowRewardedAd(string placement, Action onRewarded = null, Action<bool> onClosed = null);
    void SetAdEnable(bool value);
    void SetStickyAdEnable(bool value);
    void SetInterstitialTimeout(float timeout);
  }
}