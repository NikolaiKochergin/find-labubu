using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Loading.Steps
{
  [Serializable]
  public class WaitStep : LoadingStep
  {
    [SerializeField]  private float _seconds = 1f;

    public WaitStep() => Description = "WAIT";

    public override Func<Action<float>, UniTask> ActionAsync => Wait;

    private async UniTask Wait(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      float elapsed = 0f;

      while (elapsed < _seconds)
      {
        Report(elapsed / _seconds);
        await UniTask.NextFrame();
        elapsed += Time.deltaTime;
      }

      Report(1f);
    }

    public override void Report(float value) => base.Report(Mathf.Clamp01(value));
  }
}