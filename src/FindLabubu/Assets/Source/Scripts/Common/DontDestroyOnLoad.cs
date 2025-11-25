using UnityEngine;

namespace Source.Scripts.Common
{
  public class DontDestroyOnLoad : MonoBehaviour
  {
    private void Awake() => 
      DontDestroyOnLoad(this);
  }
}