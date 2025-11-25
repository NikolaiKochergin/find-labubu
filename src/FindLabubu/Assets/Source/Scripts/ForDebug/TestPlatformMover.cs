using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Source.Scripts.ForDebug
{
  public class TestPlatformMover : MonoBehaviour
  {
    private TweenerCore<Quaternion, Vector3, QuaternionOptions> _rotate;
    private TweenerCore<Vector3, Vector3, VectorOptions> _move;

    private void Start()
    {
      _rotate = transform
        .DORotate(new Vector3(0, 360f, 0), 10f, RotateMode.FastBeyond360)
        .SetEase(Ease.Linear)
        .SetLoops(-1);
      
      _move = transform
        .DOMoveX(2f, 4f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDestroy()
    {
      _rotate.Kill();
      _move.Kill();
    }
  }
}