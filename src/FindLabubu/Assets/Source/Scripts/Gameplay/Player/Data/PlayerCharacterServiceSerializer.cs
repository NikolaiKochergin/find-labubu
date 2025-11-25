using System;
using Source.Scripts.Gameplay.Player.Service;
using Source.Scripts.Infrastructure.Services.SaveLoad;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Data
{
  [Serializable]
  public class PlayerCharacterServiceSerializer : GameSerializer<PlayerCharacterService, PlayerCharacterData>
  {
    protected override PlayerCharacterData Serialize(PlayerCharacterService service) =>
      new()
      {
        SkinNameId = service.SkinName.Value,
        CheckPointId = service.CheckPoint.Value.Id,
      };

    protected override void Deserialize(PlayerCharacterService service, PlayerCharacterData data) => 
      service.Setup(data.SkinNameId, data.CheckPointId);

    protected override void SetupByDefault(PlayerCharacterService service) => 
      service.Setup("1", 0);
  }

  [Serializable]
  public struct PlayerCharacterData
  {
    public string SkinNameId;
    public int CheckPointId;
  }
  
  [Serializable]
  public struct SerializableVector3
  {
    public float x, y, z;

    public SerializableVector3(Vector3 v)
    {
      x = v.x;
      y = v.y;
      z = v.z;
    }

    public Vector3 ToVector3() => new(x, y, z);
  }
  
  [Serializable]
  public struct SerializableQuaternion
  {
    public float x, y, z, w;

    public SerializableQuaternion(Quaternion q)
    {
      x = q.x;
      y = q.y;
      z = q.z;
      w = q.w;
    }

    public Quaternion ToQuaternion() => new(x, y, z, w);
  }
}