using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Player;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.MotionSources
{
  public class MovingPlatform : MonoBehaviour
  {
    [SerializeField] private PlayerDetector _playerDetector;
    
    private ObservableValue<Vector3> _playerMotion;
    private ObservableValue<float> _playerRotation;

    private bool _hasPlayer;
    private Transform _player;
    private Vector3 _lastFramePosition;
    private Vector3 _lastFrameRotation;

    private void OnEnable()
    {
      _playerDetector.OnPlayerEnter += OnPlayerEnter;
      _playerDetector.OnPlayerExit += OnPlayerExit;
    }

    private void OnDisable()
    {
      _hasPlayer = false;
      _playerDetector.OnPlayerEnter -= OnPlayerEnter;
      _playerDetector.OnPlayerExit -= OnPlayerExit;
    }

    private void Update()
    {
      if(!_hasPlayer)
        return;

      Vector3 moveDelta = transform.position - _lastFramePosition;
      

      Quaternion rotationDelta = transform.rotation * Quaternion.Inverse(Quaternion.Euler(_lastFrameRotation));
      
      Vector3 playerOffsetFromPlatform = _player.position - transform.position;
      Vector3 rotatedOffset = rotationDelta * playerOffsetFromPlatform;
      Vector3 rotationOffset = rotatedOffset - playerOffsetFromPlatform;
      
      _playerMotion.Value += moveDelta + rotationOffset;
      
      float currentY = transform.rotation.eulerAngles.y;
      float rotationDeltaY = Mathf.DeltaAngle(_lastFrameRotation.y, currentY);
      _playerRotation.Value += rotationDeltaY;
      
      _lastFramePosition = transform.position;
      _lastFrameRotation = transform.rotation.eulerAngles;
    }

    private void OnPlayerEnter(Collider collider)
    {
      if(!collider.TryGetComponent(out Character player))
        return;

      _player = player.transform;
      _playerMotion = player.GetObservable<Vector3>(CharacterAPI.ExternalMotion);
      _playerRotation = player.GetObservable<float>(CharacterAPI.ExternalRotation);
      
      _lastFramePosition = transform.position;
      _lastFrameRotation = transform.rotation.eulerAngles;
      
      _hasPlayer = true;
    }

    private void OnPlayerExit(Collider _)
    {
      _hasPlayer = false;
    }
  }
}