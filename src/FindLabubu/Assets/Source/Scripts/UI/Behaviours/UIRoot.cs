using Source.Scripts.UI.Behaviours.Windows.InterstitialScreen;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Source.Scripts.UI.Behaviours
{
  public class UIRoot : MonoBehaviour
  {
    [field: SerializeField] public Transform WindowsRoot { get; private set; }
    [field: SerializeField] public Transform PopupsRoot { get; private set; }
    [field: SerializeField] public EventSystem UIInputRoot { get; private set; }
    [field: SerializeField] public InterstitialWatcher InterstitialWatcher { get; private set; }
    [field: SerializeField] public LoadingScreen LoadingScreen { get; private set; }
  }
}