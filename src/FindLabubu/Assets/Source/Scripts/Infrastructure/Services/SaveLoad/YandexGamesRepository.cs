using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  public class YandexGamesRepository : IGameRepository
  {
    private const int REQUEST_LIMIT = 100;
    private static readonly TimeSpan TimeWindow = TimeSpan.FromMinutes(5);
    
    private readonly Queue<DateTime> _requestTimestamps = new();
    private readonly SemaphoreSlim _saveSemaphore = new(1, 1);
    private string _lastSavedJson = string.Empty;
    
    public Dictionary<SaveContextId, Dictionary<string, string>> State { get; private set; }

    public async UniTask LoadState()
    {
      UniTaskCompletionSource loadCompletion = new();
      
      PlayerAccount.GetCloudSaveData(OnSuccess, OnError);
      
      await loadCompletion.Task;
      return;

      void OnSuccess(string data)
      {
        State = data == "{}"
          ? new Dictionary<SaveContextId, Dictionary<string, string>>()
          : JsonConvert.DeserializeObject<Dictionary<SaveContextId, Dictionary<string, string>>>(data);
        loadCompletion.TrySetResult();
      }

      void OnError(string err)
      {
        Debug.LogError("Get cloud save data error: " + err);
        State = new Dictionary<SaveContextId, Dictionary<string, string>>();
        loadCompletion.TrySetResult();
      }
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
        if(newJson == _lastSavedJson)
          return;
        
        await EnforceRateLimitAsync();
        bool success = await UploadToCloudAsync(newJson);

        if (success)
        {
          _lastSavedJson = newJson;
          _requestTimestamps.Enqueue(DateTime.UtcNow);
        }
        else
        {
          Debug.LogWarning("Cloud save failed, data not uploaded.");
        }
      }
      finally
      {
        _saveSemaphore.Release();
      }
    }

    private async UniTask EnforceRateLimitAsync()
    {
      while (true)
      {
        DateTime now = DateTime.UtcNow;

        while (_requestTimestamps.Count > 0 && now - _requestTimestamps.Peek() > TimeWindow) 
          _requestTimestamps.Dequeue();

        if (_requestTimestamps.Count < REQUEST_LIMIT)
          break;

        TimeSpan waitTime = TimeWindow - (now - _requestTimestamps.Peek());
        Debug.Log($"Rate limit exceeded, waiting {waitTime.TotalSeconds:F1} seconds");

        await UniTask.Delay(waitTime);
      }
    }

    private static async UniTask<bool> UploadToCloudAsync(string newJson)
    {
      UniTaskCompletionSource<bool> tcs = new();

      PlayerAccount.SetCloudSaveData(newJson, flush: true,
        onSuccessCallback: () => tcs.TrySetResult(true),
        onErrorCallback: err =>
        {
          Debug.LogError("Cloud save error: " + err);
          tcs.TrySetResult(false);
        });

      return await tcs.Task;
    }
  }
}