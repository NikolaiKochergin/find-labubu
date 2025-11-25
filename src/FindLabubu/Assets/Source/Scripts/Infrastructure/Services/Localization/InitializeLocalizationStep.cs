using System;
using Cysharp.Threading.Tasks;
using Source.Scripts.Infrastructure.Loading.Steps;
using UnityEngine.Localization.Settings;

namespace Source.Scripts.Infrastructure.Services.Localization
{
  [Serializable]
  public sealed class InitializeLocalizationStep : LoadingStep
  {
    public InitializeLocalizationStep()
    {
      Description = "INIT_LOC";
    }

    public override Func<Action<float>, UniTask> ActionAsync => Initialize;

    private async UniTask Initialize(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;

      await LocalizationSettings.InitializationOperation.ToUniTask(progress: this);
    }
  }
}