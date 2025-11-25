using System;
using Reflex.Core;
using Source.Scripts.Infrastructure.Services.RemoteConfiguration.Service;

namespace Source.Scripts.Infrastructure.Services.RemoteConfiguration
{
  [Serializable]
  public class RemoteConfigServiceInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(typeof(RemoteConfigService));
  }
}