using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Source.Scripts.Common;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Loading
{
  public class Loader
  {
    private readonly ObservableValue<string> _stepDescription = new();
    private readonly ObservableValue<float> _loadingProgress = new();
    private readonly Queue<IReadOnlyList<LoadingStep>> _loadingQueue = new();
    
    private bool _isLoading;

    public IObservableValue<string> StepDescription => _stepDescription;
    public IObservableValue<float> LoadingProgress => _loadingProgress;

    public void Load(IReadOnlyList<LoadingStep> loadingSteps)
    {
      _loadingQueue.Enqueue(loadingSteps);
      if (_isLoading)
        return;
      _isLoading = true;
      LoadAsync().Forget();
    }

    private async UniTask LoadAsync()
    {
      try
      {
        while (_loadingQueue.Count > 0)
        {
          _stepDescription.Value = string.Empty;
          _loadingProgress.Value = 0f;

          IReadOnlyList<LoadingStep> loadingSteps = _loadingQueue.Dequeue();
          List<LoadingStep> steps = loadingSteps.Where(s => !s.Off).ToList();

          if (steps.Count == 0) continue;

          float currentWeight = 0f;
          float totalWeight = steps.Sum(s => s.Weight);

          foreach (LoadingStep step in steps)
          {
            _stepDescription.Value = step.Description;
            await step.ActionAsync(stepProgress =>
              _loadingProgress.Value = totalWeight == 0f
                ? 1f
                : (currentWeight + stepProgress * step.Weight) / totalWeight);
            currentWeight += step.Weight;

#if UNITY_EDITOR
            Debug.Log($"{step.Description.InBrackets().Green()} Step completed.");
#endif
          }
          _loadingProgress.Value = 1f;
        }
      }
      catch (Exception error)
      {
        Debug.LogError($"Loading error: {error.GetType().Name}\n{error}".Red());
      }
      finally
      {
        _isLoading = false;
      }
    }
  }
}