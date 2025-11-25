using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Loading.Steps
{
  [Serializable]
  public abstract class LoadingStep : IProgress<float>
  {
    [field: SerializeField] public bool Off { get; protected set; }
    [field: SerializeField] public string Description { get; protected set; }
    [field: SerializeField] public float Weight { get; protected set; } = 1f;

    protected Action<float> OnProgressUpdated;
    public float Progress { get; private set; }

    public abstract Func<Action<float>, UniTask> ActionAsync { get; }

    public virtual void Report(float value)
    {
      Progress = value;
      OnProgressUpdated?.Invoke(Progress);
    }

#if UNITY_EDITOR
    public virtual void ValidateInEditor() => 
      Weight = Mathf.Max(Weight, 0);
#endif
  }
}