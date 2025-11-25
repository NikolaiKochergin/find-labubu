using System.Collections.Generic;
using Reflex.Core;
using Reflex.Injectors;
using Source.Scripts.Infrastructure.Loading.Steps;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Loading
{
  public class LoadingStepsInstaller : MonoBehaviour, IInstaller
  {
    [SerializeReference] 
    private List<LoadingStep> _loadingOrder = new();
    
    public void InstallBindings(ContainerBuilder builder)
    {
      builder.OnContainerBuilt += Load;
      return;

      void Load(Container container)
      {
        builder.OnContainerBuilt -= Load;

        foreach (LoadingStep step in _loadingOrder) 
          AttributeInjector.Inject(step, container);

        container
          .Resolve<Loader>()
          .Load(_loadingOrder);
      }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
      foreach (LoadingStep step in _loadingOrder) 
        step.ValidateInEditor();
    }
#endif
  }
}