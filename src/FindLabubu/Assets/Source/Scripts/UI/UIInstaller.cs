using System;
using Reflex.Core;
using Source.Scripts.UI.Behaviours.Popups.CollectedDialog;
using Source.Scripts.UI.Behaviours.Windows.Atlas;
using Source.Scripts.UI.Behaviours.Windows.HUD;
using Source.Scripts.UI.Behaviours.Windows.Settings;
using Source.Scripts.UI.Configs;
using Source.Scripts.UI.Factories;
using Source.Scripts.UI.Service;
using UnityEngine;

namespace Source.Scripts.UI
{
  [Serializable]
  public class UIInstaller : IInstaller
  {
    [SerializeField] private UIConfig _uiConfig;
    
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(_uiConfig)
        .AddSingleton(typeof(WindowFactory))
        .AddSingleton(typeof(PopupFactory))
        .AddSingleton(typeof(PresentersFactory))
        .AddSingleton(typeof(UIService))
        
        .AddTransient(typeof(HUDWindowPresenter))
        .AddTransient(typeof(AtlasWindowPresenter))
        .AddTransient(typeof(SettingsWindowPresenter))
        .AddTransient(typeof(LabubItemPresenter))
        .AddTransient(typeof(CollectedDialogPopupPresenter));
  }
}