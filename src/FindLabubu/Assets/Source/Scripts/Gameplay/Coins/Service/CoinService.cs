using System;
using System.Collections.Generic;
using Source.Scripts.Gameplay.Coins.Behaviours;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.Gameplay.Coins.Service
{
  public class CoinService
  {
    private readonly IReadOnlyDictionary<string, CoinSpawnPoint> _spawnPoint;
    private readonly GameSaveLoader _saveLoader;
    private List<string> _collectedCoins;

    public CoinService(CoinSceneBindings sceneBindings, GameSaveLoader saveLoader)
    {
      _saveLoader = saveLoader;
      _spawnPoint = sceneBindings.SpawnPoints;
    }
    
    public int CollectedCoinCount => _collectedCoins.Count;
    public int AllCount => _spawnPoint.Count;
    
    public event Action OnCollectedCoinsChanged;

    public void Setup(List<string> collectedCoins)
    {
      _collectedCoins = collectedCoins;

      SetupCoins();
    }

    public List<string> GetCollectedCoins() => 
      _collectedCoins;

    public void CollectCoin(string id)
    {
      _collectedCoins.Add(id);
      _saveLoader.Save();
      OnCollectedCoinsChanged?.Invoke();
    }

    private void SetupCoins()
    {
      foreach (KeyValuePair<string, CoinSpawnPoint> point in _spawnPoint)
      {
        if(_collectedCoins.Contains(point.Key))
          continue;

        point.Value.SpawnAndSetupCoin(this);
      }
    }
  }
}