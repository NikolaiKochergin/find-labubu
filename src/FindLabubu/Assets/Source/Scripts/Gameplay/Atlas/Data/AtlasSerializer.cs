using System;
using System.Collections.Generic;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.Gameplay.Atlas.Data
{
  [Serializable]
  public sealed class AtlasSerializer : GameSerializer<AtlasService, AtlasData>
  {
    protected override AtlasData Serialize(AtlasService service) =>
      new()
      {
        LabubuData = service.GetLabubuData(),
      };

    protected override void Deserialize(AtlasService service, AtlasData data) => 
      service.Setup(data.LabubuData);

    protected override void SetupByDefault(AtlasService service) => 
      service.Setup(DefaultData());

    private List<LabubuData> DefaultData() =>
      SaveContext switch
      {
        SaveContextId.Tutorial => new List<LabubuData> {new() {IsCollected = true, NameId = "1"}},
        _ => new List<LabubuData>()
      };
  }

  [Serializable]
  public struct AtlasData
  {
    public List<LabubuData> LabubuData;
  }

  [Serializable]
  public class LabubuData
  {
    public string NameId;
    public bool IsCollected;
  }
}