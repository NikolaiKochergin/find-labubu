using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.UI.Behaviours.Popups.BeginningMessage;
using Source.Scripts.UI.Behaviours.Windows.HUD;
using Source.Scripts.UI.Service;
using UnityEngine;
using VervePlace.YandexGames;

namespace Source.Scripts.Gameplay
{
  [Serializable]
  public class StartGameStep : LoadingStep
  {
    private UIService _ui;

    public StartGameStep()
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
      if(!PlayerPrefs.HasKey("BEGIN_POP"))
        _ui.ShowPopup<BeginningPopup>().Forget();
      
      _ui.InterstitialWatcher.Enable();
      
#if !UNITY_EDITOR
      GameplayMarkup.GameReady();
      GameplayMarkup.GameStart();
#endif
      Report(1);
    }
  }
}