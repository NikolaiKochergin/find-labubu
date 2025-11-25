using Source.Scripts.Gameplay.Coins.Service;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Infrastructure.Services.Audio.Service;
using UnityEngine;
using UnityEngine.Events;

namespace Source.Scripts.Gameplay.Coins.Behaviours
{
  public class Coin : PlayerDetector
  {
    [field: SerializeField] public string Id { get; private set; }
    [SerializeField] private UnityEvent _onCollected;
    
    private CoinService _coinService;

    public void Setup(CoinService coinService, string id)
    {
      _coinService = coinService;
      Id = id;
    }

    private void OnEnable() => 
      OnPlayerEnter += OnPlayerDetected;

    private void OnDisable() => 
      OnPlayerEnter -= OnPlayerDetected;

    private void OnPlayerDetected(Collider _)
    {
      OnPlayerEnter -= OnPlayerDetected;
      Enabled = false;
      _coinService.CollectCoin(Id);
      _onCollected?.Invoke();
    }
  }
}