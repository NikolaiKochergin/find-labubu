using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.Analytics
{
  public class DebugAnalytic : IAnalytic
  {
    public void OnSendEvent(string message) => 
      Debug.Log("[DEBUG ANALYTIC MESSAGE]:".Magenta() + $" {message}");
  }
}