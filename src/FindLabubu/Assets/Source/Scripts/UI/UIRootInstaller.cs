using System;
using Reflex.Attributes;
using Reflex.Core;
using Reflex.Injectors;
using Source.Scripts.UI.Behaviours;
using Source.Scripts.UI.Service;
using UnityEngine;

namespace Source.Scripts.UI
{
  [Serializable]
  public class UIRootInstaller : IInstaller, IDisposable
  {
    [SerializeField] private UIRoot _uiRoot;
    
    private ExtraInstallerScope _extraScope;
    
    public void InstallBindings(ContainerBuilder builder) => 
      _extraScope = new ExtraInstallerScope(extraBuilder => extraBuilder.AddSingleton(_uiRoot));

    public void Dispose() => 
      _extraScope?.Dispose();
  }
}