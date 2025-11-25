using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Services.RemoteConfiguration.Service
{
  public class RemoteConfigService
  {
    private IReadOnlyDictionary<string, string> _flags;

    public async UniTask Load()
    {
#if UNITY_EDITOR
      _flags = new Dictionary<string, string>()
      {
        ["InterstitialTimeout"] = "500",
      };
#else
      RemoteConfig.GetFlags(
        onSuccessCallback: flags => _flags = flags,
        onErrorCallback: _ => _flags = new Dictionary<string, string>());
#endif
      await UniTask.WaitUntil(() => _flags != null);
    }

    public bool TryGetFlag(string key, out int value)
    {
      value = 0;
      if (!_flags.TryGetValue(key, out string str))
        return false;
      
      if(!int.TryParse(str, out int i))
        return false;
      
      value = i;
      return true;
    }
    
    public bool TryGetFlag(string key, out float value)
    {
      value = 0f;
      if (!_flags.TryGetValue(key, out string str))
        return false;
      
      if(!float.TryParse(str, out float f))
        return false;
      
      value = f;
      return true;
    }

    public bool TryGetFlag<T>(string key, out T value) where T : class
    {
      value = null;
      if(!_flags.TryGetValue(key, out string str))
        return false;
      
      value = JsonUtility.FromJson<T>(str);
      return true;
    }
  }
}