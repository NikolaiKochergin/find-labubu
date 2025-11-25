using System;
using Reflex.Core;
using Source.Scripts.Gameplay.Input.Loaders;
using Source.Scripts.Gameplay.Input.Service;

namespace Source.Scripts.Gameplay.Input
{
  [Serializable]
  public class InputInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) => 
      builder
        .AddTransient(typeof(InputSystem_Actions))
        .AddSingleton(typeof(UIInputLoaderWithProvider), typeof(IUIInputLoader))
        .AddSingleton(typeof(InputService), typeof(IInputService));
  }
}