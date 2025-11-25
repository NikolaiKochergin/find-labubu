using System;
using Reflex.Core;
using Source.Scripts.Gameplay.Meta.Service;

namespace Source.Scripts.Gameplay.Meta
{
  [Serializable]
  public class MetaDataServiceInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(typeof(MetaDataService));
  }
}