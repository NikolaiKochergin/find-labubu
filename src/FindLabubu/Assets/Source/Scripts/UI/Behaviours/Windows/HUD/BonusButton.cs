using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  public class BonusButton : MonoBehaviour
  {
    [field: SerializeField] public Button Button { get; private set; }
    [field: SerializeField] public Image RadialSlider { get; private set; }
    [field: SerializeField] public TMP_Text TimerText { get; private set; }
    
    public UnityEvent OnReady;
    public UnityEvent OnActivate;
    public UnityEvent OnCooldown;
  }
}