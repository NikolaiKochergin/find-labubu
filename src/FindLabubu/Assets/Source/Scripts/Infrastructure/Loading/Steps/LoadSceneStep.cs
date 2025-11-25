using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Utils.SmartDebug;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Source.Scripts.Infrastructure.Loading.Steps
{
  [Serializable]
  public sealed class LoadSceneStep : LoadingStep
  {
#if UNITY_EDITOR
    [SerializeField] private SceneAsset _scene;
#endif
    [SerializeField] private string _sceneName;
    [SerializeField] private LoadSceneMode _mode = LoadSceneMode.Single;

    public LoadSceneStep() => Description = "LOAD_SCENE";
    
    public string SceneName => _sceneName;

    public override Func<Action<float>, UniTask> ActionAsync => LoadScene;

    private async UniTask LoadScene(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      
      if (string.IsNullOrEmpty(_sceneName))
      {
        Debug.LogError("Scene name is empty.".Red());
        Report(1f);
        return;
      }

      if (_sceneName == SceneManager.GetActiveScene().name)
      {
        Report(1f);
        return;
      }

      AsyncOperationHandle<SceneInstance> loading = Addressables.LoadSceneAsync(_sceneName, _mode);

      while (loading.Status != AsyncOperationStatus.Succeeded)
      {
        Report(loading.PercentComplete);
        await UniTask.NextFrame();
      }

      Report(1f);
    }

#if UNITY_EDITOR
    public override void ValidateInEditor()
    {
      base.ValidateInEditor();
      if (_scene is null) 
        return;
      
      string path = AssetDatabase.GetAssetPath(_scene);
      _sceneName = System.IO.Path.GetFileNameWithoutExtension(path);
    }
#endif
  }
}