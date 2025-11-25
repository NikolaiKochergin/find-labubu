using TMPro;
using UnityEngine;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  public class CoinWidget : MonoBehaviour
  {
    [field: SerializeField] public TMP_Text Text { get; private set; }
  }
}