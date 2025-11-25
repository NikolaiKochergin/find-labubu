using System;
using Reflex.Core;
using Source.Scripts.Infrastructure.Services.Audio.Behaviours;
using Source.Scripts.Infrastructure.Services.Audio.Service;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.Audio
{
  [Serializable]
  public class AudioSourceInstaller : IInstaller, IDisposable
  {
    [SerializeField] private AudioPlayer _audioPlayer;
    
    private ExtraInstallerScope _extraScope;

    public void InstallBindings(ContainerBuilder builder) => 
      _extraScope = new ExtraInstallerScope(extraBuilder => extraBuilder.AddSingleton(_audioPlayer));

    public void Dispose() => 
      _extraScope?.Dispose();
  }
}