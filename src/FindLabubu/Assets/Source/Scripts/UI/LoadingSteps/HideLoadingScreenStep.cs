using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.UI.Behaviours;
using Source.Scripts.UI.Service;
using UnityEngine;

namespace Source.Scripts.UI.LoadingSteps
{
  [Serializable]
  public class HideLoadingScreenStep : LoadingStep
  {
    [SerializeField, Min(0)] private float _disappearDuration = 0.5f;

    public HideLoadingScreenStep()
    {
      Description = "HIDE_LOAD";
      Weight = 0f;
    }

    private LoadingScreen _loadingScreen;

    [Inject]
    private void Construct(UIService ui) => 
      _loadingScreen = ui.LoadingScreen;

    public override Func<Action<float>, UniTask> ActionAsync => HideHud;

    private async UniTask HideHud(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      _loadingScreen.HideProgressBar();
      await _loadingScreen.ShowDisappear(_disappearDuration, Report);
      _loadingScreen.ShowProgressBar();
    }
  }
}