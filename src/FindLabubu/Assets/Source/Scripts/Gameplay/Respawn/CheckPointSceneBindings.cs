using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Source.Scripts.Gameplay.Respawn
{
  public class CheckPointSceneBindings : MonoBehaviour
  {
    [SerializeField] private List<CheckPoint> _checkPoints;
    
    public IReadOnlyDictionary<int, CheckPoint> Bindings => 
      _checkPoints
        .ToDictionary(x => x.Id, x => x);
  }
}