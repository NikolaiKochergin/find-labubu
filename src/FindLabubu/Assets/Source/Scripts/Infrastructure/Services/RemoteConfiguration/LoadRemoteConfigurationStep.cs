using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.Infrastructure.Services.Ads;
using Source.Scripts.Infrastructure.Services.RemoteConfiguration.Service;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.RemoteConfiguration
{
  [Serializable]
  public class LoadRemoteConfigurationStep : LoadingStep
  {
    private RemoteConfigService _remoteConfig;
    private IAdsService _adsService;

    public LoadRemoteConfigurationStep()
    {
      Description = "LOAD_REMOTE_CONFIGURATION";
      Weight = 1;
    }

    [Inject]
    public void Construct(RemoteConfigService remoteConfig, IAdsService adsService)
    {
      _adsService = adsService;
      _remoteConfig = remoteConfig;
    }

    public override Func<Action<float>, UniTask> ActionAsync => LoadConfiguration;

    private async UniTask LoadConfiguration(Action<float> onProgressUpdated)
    {
      OnProgressUpdated =  onProgressUpdated;

      await _remoteConfig.Load();
      if(_remoteConfig.TryGetFlag("InterstitialTimeout", out float value))
        _adsService.SetInterstitialTimeout(value);
    }
  }
}