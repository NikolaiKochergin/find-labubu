using System.Collections.Generic;
using Reflex.Core;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Lifecycle
{
  public class GameLoopInstaller : MonoBehaviour, IInstaller, IPausable
  {
    private IEnumerable<IInitializable> _initializables;
    private IEnumerable<ITickable> _tickables;

    private bool _isOnPause;

    public void InstallBindings(ContainerBuilder builder)
    {
      builder
        .AddSingleton(this, typeof(IPausable))
        .OnContainerBuilt += OnContainerBuilt;
      return;

      void OnContainerBuilt(Container container)
      {
        builder.OnContainerBuilt -= OnContainerBuilt;

        _initializables = container.All<IInitializable>();
        _tickables = container.All<ITickable>();
      }
    }

    private void Start()
    {
      foreach (IInitializable initializable in _initializables) 
        initializable.Initialize();
    }

    private void Update()
    {
      if(_isOnPause)
        return;
      
      foreach (ITickable tickable in _tickables) 
        tickable.Update();
    }

    public void OnPause() => 
      _isOnPause = true;

    public void OnResume() => 
      _isOnPause = false;
  }
}