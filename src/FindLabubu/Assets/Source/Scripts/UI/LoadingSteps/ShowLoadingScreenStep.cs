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
  public class ShowLoadingScreenStep : LoadingStep
  {
    [SerializeField, Min(0)] private float _appearDuration = 0.5f;

    public ShowLoadingScreenStep()
    {
      Description = "SHOW_LOAD";
      Weight = 0f;
    }

    private LoadingScreen _loadingScreen;

    [Inject]
    private void Construct(UIService ui) => 
      _loadingScreen = ui.LoadingScreen;

    public override Func<Action<float>, UniTask> ActionAsync => ShowHud;

    private async UniTask ShowHud(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      await _loadingScreen.ShowAppear(_appearDuration, Report);
    }
  }
}