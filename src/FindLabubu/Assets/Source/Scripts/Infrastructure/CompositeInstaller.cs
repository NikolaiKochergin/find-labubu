using System;
using System.Collections.Generic;
using System.Linq;
using Reflex.Core;
using UnityEngine;

namespace Source.Scripts.Infrastructure
{
  public class CompositeInstaller : MonoBehaviour, IInstaller
  {
    [SerializeReference] private List<IInstaller> _installers = new();
    
    public void InstallBindings(ContainerBuilder builder)
    {
      foreach(IInstaller installer in _installers)
        installer.InstallBindings(builder);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
      List<IGrouping<Type, IInstaller>> groups = _installers.GroupBy(i => i.GetType()).ToList();

      foreach (IGrouping<Type, IInstaller> group in groups.Where(group => group.Count() > 1))
        Debug.LogError($"Multiple installers of type {group.Key.Name} found");
    }
#endif
  }
}