using System;
using System.Collections.Generic;
using Reflex.Core;
using Reflex.Injectors;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  [Serializable]
  public class GameSaveLoadInstaller : IInstaller
  {
    [SerializeReference] private List<IGameSerializer> _orderedSerializers = new();

    public void InstallBindings(ContainerBuilder builder)
    {
      builder
        .AddSingleton(_orderedSerializers)
        .AddSingleton(typeof(GameSaveLoader));

      builder.OnContainerBuilt += OnContainerBuilt;
      return;

      void OnContainerBuilt(Container container)
      {
        builder.OnContainerBuilt -= OnContainerBuilt;
        
        foreach (IGameSerializer serializer in _orderedSerializers)
          AttributeInjector.Inject(serializer, container);
      }
    }
  }
}