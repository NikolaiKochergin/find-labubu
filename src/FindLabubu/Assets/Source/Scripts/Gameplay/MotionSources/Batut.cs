using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Player;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.MotionSources
{
  public class Batut : MonoBehaviour
  {
    [SerializeField] private PlayerDetector _playerDetector;
    [SerializeField] private float _jumpValue = 10f;

    private void OnEnable() => 
      _playerDetector.OnPlayerEnter += OnPlayerEnter;

    private void OnDisable() => 
      _playerDetector.OnPlayerEnter -= OnPlayerEnter;

    private void OnPlayerEnter(Collider player)
    {
      if(!player.TryGetComponent(out Character character))
        return;

      character
        .GetObservable<float>(CharacterAPI.VerticalVelocity)
        .Value += _jumpValue;
    }
  }
}