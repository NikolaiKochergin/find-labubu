using Reflex.Core;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.Injection
{
  public class SceneContainerBinder : MonoBehaviour, IInstaller
  {
    public void InstallBindings(ContainerBuilder builder)
    {
      builder.OnContainerBuilt += RebindSceneContainer;
      return;
      
      void RebindSceneContainer(Container container)
      {
        builder.OnContainerBuilt -= RebindSceneContainer;
        container.Single<SceneContainerProvider>().Container = container;
      }
    }
  }
}