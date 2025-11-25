using Reflex.Core;
using Source.Scripts.Infrastructure.Lifecycle;
using Source.Scripts.Infrastructure.Services.Audio.Service;
using UnityEngine.Scripting;

namespace Source.Scripts.Infrastructure.Services.Audio
{
  [Preserve]
  public class AudioInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(typeof(AudioService), typeof(AudioService), typeof(IPausable));
  }
}