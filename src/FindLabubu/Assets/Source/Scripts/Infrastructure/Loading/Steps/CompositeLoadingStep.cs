using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Loading.Steps
{
  [Serializable]
  public class CompositeLoadingStep : LoadingStep
  {
    [SerializeReference] private List<LoadingStep> _subSteps = new();

    public CompositeLoadingStep() => Description = "COMPOSING";

    public override Func<Action<float>, UniTask> ActionAsync => RunComposite;

    private async UniTask RunComposite(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      
      List<LoadingStep> activeSteps = _subSteps
        .Where(s => !s.Off)
        .ToList();

      if (activeSteps.Count == 0)
      {
        Report(1f);
        return;
      }
      
      float totalWeight = activeSteps.Sum(s => s.Weight);
      
      IEnumerable<UniTask> tasks = activeSteps.Select(step => step.ActionAsync(_ => 
        Report(totalWeight == 0f ? 0f : activeSteps.Sum(s => s.Progress * s.Weight/totalWeight))));

      await UniTask.WhenAll(tasks);

      Report(1f);
    }
  }
}