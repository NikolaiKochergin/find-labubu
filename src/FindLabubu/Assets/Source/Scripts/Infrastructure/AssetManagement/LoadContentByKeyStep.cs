using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Source.Scripts.Infrastructure.AssetManagement
{
  [Serializable]
  public sealed class LoadContentByKeyStep : LoadingStep
  {
    [SerializeField] private string _key;
    
    public LoadContentByKeyStep()
    {
      Description = "LOAD_CONTENT";
    }

    public override Func<Action<float>, UniTask> ActionAsync => UpdateContentAsync;

    public async UniTask UpdateContentAsync(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;

      if (string.IsNullOrEmpty(_key))
      {
        Report(1f);
        return;
      }
      
      try
      {
        AsyncOperationHandle downloadHandle = Addressables.DownloadDependenciesAsync(_key);
      
        while (!downloadHandle.IsDone && downloadHandle.IsValid())
        {
          await UniTask.Delay(100);
          Report(downloadHandle.GetDownloadStatus().Percent);
        }
      
        Report(1f);
        if (downloadHandle.Status == AsyncOperationStatus.Failed) 
          Debug.LogError("Error while downloading catalog dependencies");
      
        if(downloadHandle.IsValid())
          Addressables.Release(downloadHandle);
      
        Report(0f);
      }
      catch (Exception e)
      {
        Debug.LogError(e.ToString().Red());
      }
    }
  }
}