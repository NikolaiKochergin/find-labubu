using Reflex.Attributes;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Gameplay.Player.Behaviours;
using UnityEngine;
using UnityEngine.Events;

namespace Source.Scripts.Gameplay.Atlas.Behaviours
{
  public class Labubu : MonoBehaviour
  {
    private static readonly int IsCollected = Animator.StringToHash("isCollected");
    private static readonly int SadIdle = Animator.StringToHash("SadIdle");
    [field: SerializeField] public string NameId { get; private set; }
    [SerializeField] private Transform _labubuContainer;
    [SerializeField] private PlayerDetector _playerDetector;
    [SerializeField] private Animator _animator;
    [SerializeField] private UnityEvent<bool> _onSetupCollected;
    [SerializeField] private UnityEvent _onCollected;
    
    private AtlasService _atlas;

    [Inject]
    private void Construct(AtlasService atlas) => 
      _atlas = atlas;

    public void Setup(bool isCollected)
    {
      SetupView(isCollected);
      _atlas.OnCollectedChanged += OnCollectedChanged;
      _playerDetector.OnPlayerEnter += OnPlayerDetected;
    }

    private void OnDestroy()
    {
      _atlas.OnCollectedChanged -= OnCollectedChanged;
      _playerDetector.OnPlayerEnter -= OnPlayerDetected;
    }

    private void OnPlayerDetected(Collider _) => 
      _atlas.UnlockLabubu(NameId);

    private void OnCollectedChanged(string nameId, bool isCollected)
    {
      if(nameId == NameId)
        SetCollectedView(isCollected);
    }

    private void SetCollectedView(bool isCollected)
    {
      _playerDetector.Enabled = !isCollected;
      _animator.SetBool(IsCollected, isCollected);
      if(isCollected)
        _onCollected?.Invoke();
    }

    private void SetupView(bool isCollected)
    {
      _playerDetector.Enabled = !isCollected;
      _animator.Play(SadIdle);
      _animator.SetBool(IsCollected, isCollected);
      _onSetupCollected?.Invoke(isCollected);
    }
  }
}