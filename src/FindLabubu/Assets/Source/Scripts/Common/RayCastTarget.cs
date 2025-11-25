using UnityEngine;
using UnityEngine.UI;

namespace Source.Scripts.Common
{
  [RequireComponent(typeof(CanvasRenderer))]
  public class RayCastTarget : Graphic
  {
    public override void SetMaterialDirty() { }
    public override void SetVerticesDirty() { }
  }
}