using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.UI.Behaviours.Windows.HUD;
using Source.Scripts.UI.Service;
using VervePlace.YandexGames;

namespace Source.Scripts.Gameplay
{
  [Serializable]
  public class StartTutorialGameStep : LoadingStep
  {
    private UIService _ui;

    public StartTutorialGameStep()
    {
      Description = "START_GAME";
      Weight = 0;
    }

    [Inject]
    public void Construct(UIService ui) => 
      _ui = ui;

    public override Func<Action<float>, UniTask> ActionAsync => StartGame;

    private async UniTask StartGame(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;

      await UniTask.NextFrame();

      _ui.Open<HUDWindow>().Forget();
      
#if !UNITY_EDITOR
      GameplayMarkup.GameReady();
      GameplayMarkup.GameStart();
#endif
      Report(1);
    }
  }
}