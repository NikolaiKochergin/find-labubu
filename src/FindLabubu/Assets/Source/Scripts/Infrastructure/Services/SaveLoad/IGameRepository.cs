using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  public interface IGameRepository
  {
    Dictionary<SaveContextId, Dictionary<string, string>> State { get; }
    UniTask LoadState();
    UniTaskVoid SaveState();
  }
}