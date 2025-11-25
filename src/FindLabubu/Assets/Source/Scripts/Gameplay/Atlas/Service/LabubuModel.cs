using Source.Scripts.Gameplay.Atlas.Behaviours;
using Source.Scripts.Gameplay.Atlas.StaticData;
using UnityEngine;

namespace Source.Scripts.Gameplay.Atlas.Service
{
  public class LabubuModel : ILabubuModel
  {
    public LabubuModel(LabubuConfig config, Labubu labubu, bool isCollected)
    {
      Labubu = labubu;
      Config = config;
      IsCollected = isCollected;
      labubu?.Setup(isCollected);
    }

    private Labubu Labubu { get; }
    public LabubuConfig Config { get; }
    public bool IsCollected { get; set; }
    public Vector3 Position => Labubu.transform.position;
  }
}