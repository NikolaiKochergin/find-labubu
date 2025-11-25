using System.Collections.Generic;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  public interface IGameSerializer
  {
    SaveContextId SaveContext { get; }
    void Serialize(IDictionary<string, string> saveState);
    void Deserialize(IReadOnlyDictionary<string, string> loadState);
    void SetupDefault();
  }
}