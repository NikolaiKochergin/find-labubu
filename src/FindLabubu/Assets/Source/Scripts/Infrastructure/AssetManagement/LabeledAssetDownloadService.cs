using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Source.Scripts.Infrastructure.AssetManagement
{
  public class LabeledAssetDownloadService : IAssetDownloadService
  {
    public const string RemoteLabel = "remote";
    
    private readonly IAssetLoadReporter _loadReporter;
    private long _downloadSize;

    public LabeledAssetDownloadService(IAssetLoadReporter loadReporter) => 
      _loadReporter = loadReporter;
    
    public async UniTask InitializeDownloadDataAsync()
    {
      await Addressables.InitializeAsync().ToUniTask();
      await UpdateCatalogsAsync();
    }

    public float GetDownloadSizeMb() => 
      SizeToMb(_downloadSize);

    public async UniTask UpdateContentAsync(string key, Action onDownloadErrorCallback = null)
    {
      try
      {
        AsyncOperationHandle downloadHandle = Addressables.DownloadDependenciesAsync(key);
      
        while (!downloadHandle.IsDone && downloadHandle.IsValid())
        {
          await UniTask.Delay(100);
          _loadReporter.Report(downloadHandle.GetDownloadStatus().Percent);
        }
      
        _loadReporter.Report(1f);
        if (downloadHandle.Status == AsyncOperationStatus.Failed) 
          Debug.LogError("Error while downloading catalog dependencies");
      
        if(downloadHandle.IsValid())
          Addressables.Release(downloadHandle);
      
        _loadReporter.Reset();
      }
      catch (Exception e)
      {
        Console.WriteLine(e);
        onDownloadErrorCallback?.Invoke();
      }
    }

    private static async UniTask UpdateCatalogsAsync()
    {
      List<string> catalogsToUpdate = await Addressables.CheckForCatalogUpdates().ToUniTask();
      if (catalogsToUpdate.IsNullOrEmpty())
        return;

      await Addressables.UpdateCatalogs(catalogsToUpdate).ToUniTask();
    }

    private async UniTask UpdateDownloadSizeAsync(string key)
    {
      try
      {
        _downloadSize = await Addressables
          .GetDownloadSizeAsync(key)
          .ToUniTask();
      }
      catch (Exception e)
      {
        Console.WriteLine(e);
      }
    }

    private static float SizeToMb(long downloadSize) => downloadSize * 1f / 1048576;
  }
}