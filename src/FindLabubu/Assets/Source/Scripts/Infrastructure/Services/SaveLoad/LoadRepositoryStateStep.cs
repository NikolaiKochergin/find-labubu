using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Source.Scripts.Infrastructure.Loading.Steps;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  [Serializable]
  public class LoadRepositoryStateStep : LoadingStep
  {
    private IGameRepository _gameRepository;

    public LoadRepositoryStateStep() => 
      Description = "LOAD_REP";

    [Inject]
    public void Construct(IGameRepository gameRepository) => 
      _gameRepository = gameRepository;

    public override Func<Action<float>, UniTask> ActionAsync => LoadState;

    private async UniTask LoadState(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      
      Report(0f);
      await _gameRepository.LoadState();
      Report(1f);
    }
  }
}