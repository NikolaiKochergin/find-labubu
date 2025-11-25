using System;
using Reflex.Core;
using Source.Scripts.Infrastructure.Services.Pause.Service;
using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Services.Pause
{
  [Serializable]
  public class GamePauseInstaller : IInstaller, IDisposable
  {
    private Container _container;

    public void InstallBindings(ContainerBuilder builder)
    {
      builder
        .AddSingleton(typeof(PauseService))
        .OnContainerBuilt += OnContainerBuilt;
      return;

      void OnContainerBuilt(Container container)
      {
        _container = container;
        
        builder.OnContainerBuilt -= OnContainerBuilt;
#if !UNITY_EDITOR
        GameplayMarkup.GamePaused += container.Resolve<PauseService>().OnGamePaused;
#endif
      }
    }

    public void Dispose()
    {
#if !UNITY_EDITOR
      GameplayMarkup.GamePaused -= _container.Resolve<PauseService>().OnGamePaused;
#endif
    }
  }
}