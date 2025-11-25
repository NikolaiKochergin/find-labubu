using UnityEngine;

namespace Source.Scripts.Gameplay.Player
{
  public class Character : MonoBehaviour
  {
    [SerializeField] private CharacterCore _core;
    [SerializeField] private CharacterView _view;
    
    private void Awake()
    {
      _core.Compose();
      _view.Compose(_core);
    }

    private void OnEnable() => 
      _view.Enable();

    private void OnDisable() => 
      _view.Disable();
    
    private void Update()
    {
      _core.Update();
      _view.Update();
    }

    private void LateUpdate() =>
      _core.LateUpdate();
  }
}