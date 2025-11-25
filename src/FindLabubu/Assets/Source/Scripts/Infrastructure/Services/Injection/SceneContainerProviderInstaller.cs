using System;
using Reflex.Core;

namespace Source.Scripts.Infrastructure.Services.Injection
{
  [Serializable]
  public class SceneContainerProviderInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder.AddSingleton(typeof(SceneContainerProvider));
  }
}