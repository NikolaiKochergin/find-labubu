using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.Gameplay.Input.Behaviours
{
  public class UIInput : MonoBehaviour
  {
    [field: SerializeField] public Joystick Joystick { get; private set; }
    [field: SerializeField] public TouchLookInput TouchLookInput { get; private set; }
    [field: SerializeField] public Button JumpButton { get; private set; }
    [field: SerializeField] public GameObject TutorialPCInfo { get; private set; }
  }
}