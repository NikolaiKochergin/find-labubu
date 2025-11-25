using System;
using Reflex.Core;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  [Serializable]
  public class GameRepositoryInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder
#if UNITY_EDITOR
        .AddSingleton(typeof(PlayerPrefsRepository), typeof(IGameRepository));
#else
        .AddSingleton(typeof(YandexGamesRepository), typeof(IGameRepository));
#endif
  }
}