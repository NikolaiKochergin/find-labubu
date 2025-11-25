using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Reflex.Extensions;
using Source.Scripts.Gameplay.Input.Service;
using Source.Scripts.Infrastructure.Services.Ads;
using Source.Scripts.UI.Behaviours.Windows.Atlas;
using Source.Scripts.UI.Service;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Source.Scripts.UI.Behaviours.Windows.InterstitialScreen
{
  public class InterstitialWatcher : MonoBehaviour
  {
    [SerializeField] private InterstitialTimer _interstitialTimer;
    [SerializeField] private int _secondsToShowInterstitial = 2;
    
    private IAdsService _ads;
    private UIService _ui;

    private void Awake() => 
      Disable();

    [Inject]
    private void Construct(IAdsService ads, UIService ui)
    {
      _ui = ui;
      _ads = ads;
    }

    public void Enable()
    {
      if (!_ads.IsAdEnabled)
      {
        Disable();
        return;
      }
      
      if(_ui.TryGet(out AtlasWindow _))
        return;
      
      if (_ads.InterstitialAdRemainTime <= 0)
        _ads.ShowInterstitialAd(onClosed: () => gameObject.SetActive(true));
      else
        gameObject.SetActive(true);
    }

    public void Disable()
    {
      gameObject.SetActive(false);
    }

    private void Update()
    {
      if(_interstitialTimer.IsRunning || !_ads.IsAdEnabled)
        return;
      
      if (_ads.InterstitialAdRemainTime <= 0)
        ShowInterstitialAfterTimerCountdown().Forget();
    }

    private async UniTaskVoid ShowInterstitialAfterTimerCountdown()
    {
      IInputService input = SceneManager.GetActiveScene().GetSceneContainer().Resolve<IInputService>();
      input.DisablePlayerInput();
      await _interstitialTimer.ShowCountdown(_secondsToShowInterstitial);
      input.EnablePlayerInput();
      _ads.ShowInterstitialAd(onClosed: () =>
      {
        _interstitialTimer.Disable();
      });
    }
  }
}