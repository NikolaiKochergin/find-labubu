using UnityEngine;

namespace Source.Scripts.UI.Behaviours.Windows
{
  public abstract class MonoWindow : MonoBehaviour
  {
    public virtual void Open()
    {
      gameObject.SetActive(true);
    }

    public virtual void Close()
    {
      Destroy(gameObject);
    }
  }
}