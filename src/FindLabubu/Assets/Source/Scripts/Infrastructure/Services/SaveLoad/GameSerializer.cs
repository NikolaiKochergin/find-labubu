using System.Collections.Generic;
using Newtonsoft.Json;
using Reflex.Attributes;
using UnityEngine;

namespace Source.Scripts.Infrastructure.Services.SaveLoad
{
  public abstract class GameSerializer<TService, TData> : IGameSerializer
  {
    [field: SerializeField] public SaveContextId SaveContext { get; private set; }
    
    private static string Key => typeof(TData).Name;

    [Inject]
    private TService _service;

    public void Serialize(IDictionary<string, string> saveState)
    {
      TData data = Serialize(_service);
      saveState[Key] = JsonConvert.SerializeObject(data);
    }

    public void Deserialize(IReadOnlyDictionary<string, string> loadState)
    {
      if(!loadState.TryGetValue(Key, out string json))
        return;
      
      TData data = JsonConvert.DeserializeObject<TData>(json);
      Deserialize(_service, data);
    }

    public void SetupDefault() => 
      SetupByDefault(_service);

    protected abstract TData Serialize(TService service);
    protected abstract void Deserialize(TService service, TData data);
    protected virtual void SetupByDefault(TService service){}
  }
}