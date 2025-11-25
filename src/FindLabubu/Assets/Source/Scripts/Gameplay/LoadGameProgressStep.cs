using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.Gameplay
{
  [Serializable]
  public class LoadGameProgressStep : LoadingStep
  {
    private GameSaveLoader _saveLoader;

    public LoadGameProgressStep()
    {
      Description = "LOAD_PROG";
      Weight = 0f;
    }

    [Inject]
    public void Construct(GameSaveLoader saveLoader) => 
      _saveLoader = saveLoader;

    public override Func<Action<float>, UniTask> ActionAsync => LoadProgress;

    private UniTask LoadProgress(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      
      Report(0);
      _saveLoader.Load();
      Report(1);
      
      return UniTask.CompletedTask;
    }
  }
}