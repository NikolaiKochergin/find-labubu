using System.Collections.Generic;
using Source.Scripts.Infrastructure.Lifecycle;
using Source.Scripts.UI.Service;
using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Services.Pause.Service
{
  public class PauseService
  {
    private readonly IEnumerable<IPausable> _pausables;
    private UIService _ui;

    public PauseService(IEnumerable<IPausable> pausables, UIService ui)
    {
      _ui = ui;
      _pausables = pausables;
    }

    public void Pause()
    {
      OnGamePaused(true);
#if !UNITY_EDITOR
      GameplayMarkup.GameStop();
#endif
    }

    public void Resume()
    {
      OnGamePaused(false);
#if !UNITY_EDITOR
      GameplayMarkup.GameStart();
#endif
    }

    public void OnGamePaused(bool isPaused)
    {
      if(isPaused)
        _ui.InterstitialWatcher.Disable();
      else
        _ui.InterstitialWatcher.Enable();

      if (isPaused)
        foreach (IPausable pausable in _pausables) 
          pausable.OnPause();
      else
        foreach (IPausable pausable in _pausables)
          pausable.OnResume();
    }
  }
}