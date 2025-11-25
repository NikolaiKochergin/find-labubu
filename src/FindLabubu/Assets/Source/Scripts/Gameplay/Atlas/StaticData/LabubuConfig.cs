using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Source.Scripts.Gameplay.Atlas.StaticData
{
  [Serializable]
  public class LabubuConfig
  {
    [field: SerializeField] public string NameId { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }
    [field: SerializeField] public AssetReferenceGameObject Reference { get; private set; }
    [field: SerializeField] public string Description { get; private set; }
  }
}