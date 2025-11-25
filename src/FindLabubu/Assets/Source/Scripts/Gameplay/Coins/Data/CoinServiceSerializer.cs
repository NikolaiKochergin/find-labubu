using System;
using System.Collections.Generic;
using Source.Scripts.Gameplay.Coins.Service;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.Gameplay.Coins.Data
{
  [Serializable]
  public class CoinServiceSerializer : GameSerializer<CoinService, CoinsData>
  {
    protected override CoinsData Serialize(CoinService service) =>
      new()
      {
        CollectedCoins = service.GetCollectedCoins(),
      };

    protected override void Deserialize(CoinService service, CoinsData data) =>
      service.Setup(data.CollectedCoins);

    protected override void SetupByDefault(CoinService service) => 
      service.Setup(new List<string>());
  }

  [Serializable]
  public struct CoinsData
  {
    public List<string> CollectedCoins;
  }
}