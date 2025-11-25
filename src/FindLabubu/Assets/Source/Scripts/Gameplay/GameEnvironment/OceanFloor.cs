using Reflex.Attributes;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Player.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.GameEnvironment
{
  public class OceanFloor : PlayerDetector
  {
    private PlayerCharacterService _player;

    [Inject]
    private void Construct(PlayerCharacterService player) => 
      _player = player;

    private void Awake() => 
      OnPlayerEnter += OnPlayerDetected;

    private void OnDestroy() => 
      OnPlayerEnter -= OnPlayerDetected;

    private void OnPlayerDetected(Collider _) => 
      _player.Warp(_player.CheckPoint.Value);
  }
}