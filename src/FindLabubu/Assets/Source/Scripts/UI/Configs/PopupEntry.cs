using System;
using Source.Scripts.Infrastructure.Services.StaticData.References;
using Source.Scripts.UI.Behaviours.Popups;

namespace Source.Scripts.UI.Configs
{
  [Serializable]
  public class PopupEntry
  {
    public ComponentReference<MonoPopup> PopupReference;
    public string TypeName;
  }
}