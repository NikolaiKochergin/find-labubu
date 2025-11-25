using System;
using Source.Scripts.Infrastructure.Services.StaticData.References;
using Source.Scripts.UI.Behaviours.Windows;

namespace Source.Scripts.UI.Configs
{
  [Serializable]
  public class WindowEntry
  {
    public ComponentReference<MonoWindow> WindowReference;
    public string TypeName;
  }
}