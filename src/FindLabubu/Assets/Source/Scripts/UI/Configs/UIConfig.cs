using System;
using System.Collections.Generic;
using System.Linq;
using Source.Scripts.Infrastructure.Services.StaticData.References;
using Source.Scripts.UI.Behaviours.Popups;
using Source.Scripts.UI.Behaviours.Windows;
using UnityEngine;

namespace Source.Scripts.UI.Configs
{
  [CreateAssetMenu(
    menuName = "FindAMeme/Create UIConfig", 
    fileName = "UIConfig")]
  public class UIConfig : ScriptableObject
  {
    [SerializeField] private List<WindowEntry> _windowEntries = new();
    [SerializeField] private List<PopupEntry> _popupEntries = new();
    
    public IReadOnlyDictionary<Type, ComponentReference<MonoWindow>> Windows => 
      _windowEntries
        .ToDictionary(w => Type.GetType(w.TypeName), w => w.WindowReference);

    public IReadOnlyDictionary<Type, ComponentReference<MonoPopup>> Popups =>
      _popupEntries
        .ToDictionary(p => Type.GetType(p.TypeName), p => p.PopupReference);
  }
}