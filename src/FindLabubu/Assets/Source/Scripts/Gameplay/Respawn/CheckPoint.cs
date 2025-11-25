using Reflex.Attributes;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Player.Service;
using Source.Scripts.Infrastructure.Services.SaveLoad;
using UnityEngine;
using UnityEngine.Events;

namespace Source.Scripts.Gameplay.Respawn
{
  public class CheckPoint : MonoBehaviour
  {
    [field: SerializeField] public int Id { get; private set; }
    [SerializeField] private PlayerDetector _playerDetector;
    [SerializeField] private UnityEvent<bool> _onSetupCurrent;
    [SerializeField] private UnityEvent _onActivated;
    [SerializeField] private UnityEvent _onDeactivated;
    
    private PlayerCharacterService _player;
    private GameSaveLoader _saveLoader;

    public Vector3 Position => transform.position;
    public Quaternion Rotation => transform.rotation;

    [Inject]
    private void Construct(PlayerCharacterService player, GameSaveLoader saveLoader)
    {
      _player = player;
      _saveLoader = saveLoader;
    }

    private void Awake() => 
      _playerDetector.Enabled = false;

    public void Setup()
    {
      SetupView();
      
      _player.CheckPoint.ValueChanged += OnCheckPointChanged;
      _playerDetector.OnPlayerEnter += OnPlayerDetected;
    }

    private void OnDestroy()
    {
      _player.CheckPoint.ValueChanged -= OnCheckPointChanged;
      _playerDetector.OnPlayerEnter -= OnPlayerDetected;
    }

    private void OnPlayerDetected(Collider _)
    {
      _player.SetCheckPoint(this);
      _saveLoader.Save();
    }

    private void OnCheckPointChanged(CheckPoint checkPoint)
    {
      _playerDetector.Enabled = checkPoint.Id != Id;
      
      if(_playerDetector.Enabled)
        _onActivated?.Invoke();
      else
        _onDeactivated?.Invoke();
    }

    private void SetupView()
    {
      bool isCurrent = _player.CheckPoint.Value.Id == Id;
      _playerDetector.Enabled = !isCurrent;
      _onSetupCurrent?.Invoke(isCurrent);
    }
  }
}