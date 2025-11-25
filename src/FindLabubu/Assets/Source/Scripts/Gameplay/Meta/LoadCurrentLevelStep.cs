using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Gameplay.Meta.Service;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Source.Scripts.Gameplay.Meta
{
  [Serializable]
  public sealed class LoadCurrentLevelStep : LoadingStep
  {
    [SerializeField] private LoadSceneMode _mode = LoadSceneMode.Single;
    
    private MetaDataService _metaData;

    public LoadCurrentLevelStep() => Description = "LOAD_LEVEL";

    public override Func<Action<float>, UniTask> ActionAsync => LoadScene;

    [Inject]
    public void Construct(MetaDataService metaData) => 
      _metaData = metaData;

    private async UniTask LoadScene(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;

      string sceneName = _metaData.CurrentLevelName;
      
      if (string.IsNullOrEmpty(sceneName))
      {
        Debug.LogError("Scene name is empty.".Red());
        Report(1f);
        return;
      }

      if (sceneName == SceneManager.GetActiveScene().name)
      {
        Report(1f);
        return;
      }

      AsyncOperationHandle<SceneInstance> loading = Addressables.LoadSceneAsync(sceneName, _mode);

      while (loading.Status != AsyncOperationStatus.Succeeded)
      {
        Report(loading.PercentComplete);
        await UniTask.NextFrame();
      }

      Report(1f);
    }
  }
}