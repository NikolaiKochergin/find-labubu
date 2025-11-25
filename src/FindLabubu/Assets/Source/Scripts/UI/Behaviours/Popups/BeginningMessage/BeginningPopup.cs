using UnityEngine;

namespace Source.Scripts.UI.Behaviours.Popups.BeginningMessage
{
  public class BeginningPopup : MonoPopup
  {
    public override void Close()
    {
      PlayerPrefs.SetInt("BEGIN_POP", 1);
      base.Close();
    }
  }
}