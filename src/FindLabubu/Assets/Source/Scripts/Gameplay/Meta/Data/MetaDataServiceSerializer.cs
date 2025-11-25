using System;
using Source.Scripts.Gameplay.Meta.Service;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.Gameplay.Meta.Data
{
  [Serializable]
  public class MetaDataServiceSerializer : GameSerializer<MetaDataService, MetaData>
  {
    protected override MetaData Serialize(MetaDataService service) =>
      new()
      {
        CurrentLevelName = service.CurrentLevelName,
      };

    protected override void Deserialize(MetaDataService service, MetaData data) => 
      service.Setup(data.CurrentLevelName);

    protected override void SetupByDefault(MetaDataService service) => 
      service.Setup("TutorialShip");
  }

  [Serializable]
  public struct MetaData
  {
    public string CurrentLevelName;
  }
}