using System;
using System.Collections.Generic;
using System.Linq;
using Source.Scripts.Gameplay.Atlas.Data;
using Source.Scripts.Gameplay.Atlas.Factory;
using Source.Scripts.Gameplay.Atlas.StaticData;
using Source.Scripts.Infrastructure.Services.SaveLoad;

namespace Source.Scripts.Gameplay.Atlas.Service
{
  public class AtlasService
  {
    private readonly LabubuDatabase _labubuDatabase;
    private readonly LabubuFactory _labubuFactory;
    private readonly GameSaveLoader _saveLoader;
    private Dictionary<string, LabubuModel>  _models = new();

    public AtlasService(LabubuDatabase labubuDatabase, LabubuFactory labubuFactory, GameSaveLoader saveLoader)
    {
      _labubuDatabase = labubuDatabase;
      _labubuFactory = labubuFactory;
      _saveLoader = saveLoader;
    }
    
    public int Count => _models.Count;

    public event Action<string, bool> OnCollectedChanged;

    public void Setup(List<LabubuData> savedData)
    {
      Dictionary<string, bool> savedMap = savedData.ToDictionary(x => x.NameId, x => x.IsCollected);
      
      _models = _labubuDatabase.LabubuConfigs
        .ToDictionary(
          kvp =>  kvp.Key,
          kvp => new LabubuModel(
            config: kvp.Value,
            labubu: _labubuFactory.CreateLabubu(kvp.Key),
            isCollected: savedMap.TryGetValue(kvp.Key, out bool isCollected) && isCollected));
    }

    public List<LabubuData> GetLabubuData() =>
      _models
        .Select(kvp => new LabubuData
        {
          NameId = kvp.Key,
          IsCollected = kvp.Value.IsCollected
        })
        .ToList();

    public bool TryGetModel(string nameId, out ILabubuModel model)
    {
      bool result = _models.TryGetValue(nameId, out LabubuModel m);
      model = m;
      return result;
    }

    public IReadOnlyCollection<LabubuModel> GetAll() => _models.Values;

    public void UnlockLabubu(string nameId)
    {
      if (_models.TryGetValue(nameId, out LabubuModel model) && !model.IsCollected)
      {
        model.IsCollected = true;
        _saveLoader.Save();
        OnCollectedChanged?.Invoke(nameId, true);
      }
    }
  }
}