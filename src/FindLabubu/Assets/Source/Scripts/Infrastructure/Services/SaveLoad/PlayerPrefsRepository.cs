using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  public class PlayerPrefsRepository : IGameRepository
  {
    private const string GAME_STATE_KEY = "GameState";
    private readonly SemaphoreSlim _saveSemaphore = new(1, 1);
    private string _lastSavedJson = string.Empty;
    
    public Dictionary<SaveContextId, Dictionary<string, string>> State { get; private set; }

    public UniTask LoadState()
    {
      string json = PlayerPrefs.GetString(GAME_STATE_KEY, "{}");
#if UNITY_EDITOR
      Debug.Log("[Load]: ".Cyan() + json);
#endif
      State = json == "{}"
        ? new Dictionary<SaveContextId, Dictionary<string, string>>()
        : JsonConvert.DeserializeObject<Dictionary<SaveContextId, Dictionary<string, string>>>(json);
      
      return UniTask.CompletedTask;
    }

    public async UniTaskVoid SaveState()
    {
      string json = JsonConvert.SerializeObject(State);
      await TrySaveAsync(json);
    }
    
    private async UniTask TrySaveAsync(string newJson)
    {
      await _saveSemaphore.WaitAsync();
      try
      {
        if (newJson == _lastSavedJson)
          return;

        await SaveToPlayerPrefsAsync(newJson);

        _lastSavedJson = newJson;
      }
      finally
      {
        _saveSemaphore.Release();
      }
    }

    private static UniTask SaveToPlayerPrefsAsync(string json)
    {
      PlayerPrefs.SetString(GAME_STATE_KEY, json);
      PlayerPrefs.Save();

#if UNITY_EDITOR
      Debug.Log("[Save]: ".Cyan() + json);
#endif
      return UniTask.CompletedTask;
    }
  }
}