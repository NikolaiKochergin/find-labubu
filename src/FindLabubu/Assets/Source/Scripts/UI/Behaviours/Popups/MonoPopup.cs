using UnityEngine;

namespace Source.Scripts.UI.Behaviours.Popups
{
  public abstract class MonoPopup : MonoBehaviour
  {
    public virtual void Open(params object[] args) => 
      gameObject.SetActive(true);

    public virtual void Close() => 
      Destroy(gameObject);
  }
}