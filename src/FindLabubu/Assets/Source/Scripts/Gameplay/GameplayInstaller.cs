using System;
using Reflex.Core;
using Source.Scripts.Gameplay.Atlas.Behaviours;
using Source.Scripts.Gameplay.Atlas.Factory;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Gameplay.Atlas.StaticData;
using Source.Scripts.Gameplay.CharacterDiscoveryNotifier.Service;
using Source.Scripts.Gameplay.Coins.Behaviours;
using Source.Scripts.Gameplay.Coins.Service;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Player.Bonuses;
using Source.Scripts.Gameplay.Player.Service;
using Source.Scripts.Gameplay.Respawn;
using Source.Scripts.Infrastructure.Lifecycle;
using UnityEngine;

namespace Source.Scripts.Gameplay
{
  [Serializable]
  public class GameplayInstaller : IInstaller
  {
    [SerializeField] private LabubuDatabase _labubuDatabase;
    [SerializeField] private LabubuSceneBindings _labubuSceneBindings;
    [SerializeField] private CheckPointSceneBindings _checkPointSceneBindings;
    [SerializeField] private CoinSceneBindings _coinSceneBindings;
    [SerializeField] private PlayerCharacter _playerCharacter;
    [SerializeField] private BonusManager _bonusManager;
    
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(_labubuDatabase)
        .AddSingleton(_labubuSceneBindings)
        .AddSingleton(_checkPointSceneBindings)
        .AddSingleton(_coinSceneBindings)
        .AddSingleton(_playerCharacter)
        .AddSingleton(_bonusManager)
        .AddSingleton(typeof(LabubuFactory))
        .AddSingleton(typeof(AtlasService))
        .AddSingleton(typeof(CoinService))
        .AddSingleton(typeof(CharacterDiscoveryNotifierService), typeof(CharacterDiscoveryNotifierService), typeof(IInitializable))
        .AddSingleton(typeof(PlayerCharacterService), typeof(PlayerCharacterService), typeof(IPausable));
  }
}