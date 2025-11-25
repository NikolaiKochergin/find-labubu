using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Source.Scripts.Gameplay.Atlas.Behaviours
{
  public class LabubuSceneBindings : MonoBehaviour
  {
    [SerializeField] private List<Labubu> _labubus;

    public IReadOnlyDictionary<string, Labubu> Bindings =>
      _labubus
        .Where(x => x.NameId != string.Empty)
        .ToDictionary(
        x => x.NameId, x => x);
  }
}