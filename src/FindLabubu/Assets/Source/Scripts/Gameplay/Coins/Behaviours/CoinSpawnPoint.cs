using Source.Scripts.Gameplay.Coins.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.Coins.Behaviours
{
  [ExecuteInEditMode]
  [SelectionBase]
  public class CoinSpawnPoint : MonoBehaviour
  {
    [field: SerializeField] public string Id { get; private set; }
    [SerializeField] private Coin _coinPrefab;

    public void SpawnAndSetupCoin(CoinService coinService) => 
      Instantiate(_coinPrefab, transform).Setup(coinService, Id);
  }
}
