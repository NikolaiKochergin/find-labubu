using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VervePlace.YandexGames;

namespace Source.Scripts.Infrastructure.Loading.Steps
{
  [Serializable]
  public sealed class YandexSDKInitializeStep : LoadingStep
  {
#if UNITY_EDITOR
    [SerializeField, Min(0)] private float _fakeDelay;
#endif
    public YandexSDKInitializeStep() => Description = "INIT_YSDK";

    public override Func<Action<float>, UniTask> ActionAsync => Action;

    private async UniTask Action(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
#if UNITY_EDITOR
      await UniTask.Delay(TimeSpan.FromSeconds(_fakeDelay));
#else
      await YandexGamesSDK.Initialize().ToUniTask();
#endif
      Report(1f);
    }
  }
}