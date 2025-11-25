using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Source.Scripts.Gameplay.Coins.Behaviours
{
  public class CoinSceneBindings : MonoBehaviour
  {
    [SerializeField] private List<CoinSpawnPoint> _spawnPoints = new();
    
    public IReadOnlyDictionary<string, CoinSpawnPoint> SpawnPoints => 
      _spawnPoints
        .Where(x => x.Id != string.Empty)
        .ToDictionary(x => x.Id, x => x);
  }
}