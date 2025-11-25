using System.Collections.Generic;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  public class GameSaveLoader
  {
    private readonly IGameRepository _repository;
    private readonly IEnumerable<IGameSerializer> _orderedSerializers;

    public GameSaveLoader(IGameRepository repository, List<IGameSerializer> orderedSerializers)
    {
      _repository = repository;
      _orderedSerializers = orderedSerializers;
    }

    public void Load()
    {
      if (_repository.State == null)
      {
        Debug.LogWarning("Repository not loaded. Did you forget to call LoadState()?".Red());
        return;
      }
      
      foreach (IGameSerializer serializer in _orderedSerializers)
      {
        if(_repository.State.TryGetValue(serializer.SaveContext, out Dictionary<string, string> context))
          serializer.Deserialize(context);
        else
          serializer.SetupDefault();
      }
    }

    public void Save()
    {
      foreach (IGameSerializer serializer in _orderedSerializers)
      {
        if(!_repository.State.ContainsKey(serializer.SaveContext))
          _repository.State.Add(serializer.SaveContext, new Dictionary<string, string>());
          
        serializer.Serialize(_repository.State[serializer.SaveContext]);
      }

      _repository.SaveState();
    }
  }
}