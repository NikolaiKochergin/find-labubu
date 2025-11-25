using Source.Scripts.Gameplay.Atlas.StaticData;
using UnityEngine;

namespace Source.Scripts.Gameplay.Atlas.Service
{
  public interface ILabubuModel
  {
    LabubuConfig Config { get; }
    Vector3 Position { get; }
    bool IsCollected { get; }
  }
}