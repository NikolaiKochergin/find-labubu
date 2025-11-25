using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Reflex.Injectors;
using Source.Scripts.Infrastructure.AssetManagement;
using Source.Scripts.Infrastructure.Services.Injection;
using Source.Scripts.Infrastructure.Services.StaticData.References;
using Source.Scripts.UI.Behaviours.Popups;
using Source.Scripts.UI.Configs;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Source.Scripts.UI.Factories
{
  public class PopupFactory
  {
    private readonly SceneContainerProvider _provider;
    private readonly IAssetProvider _assetProvider;
    private readonly IReadOnlyDictionary<Type, ComponentReference<MonoPopup>> _popupsMap;

    public PopupFactory(SceneContainerProvider provider, UIConfig config, IAssetProvider assetProvider)
    {
      _assetProvider = assetProvider;
      _provider = provider;
      _popupsMap = config.Popups;
    }
    
    public async UniTask<T> Create<T>(Transform popupRoot) where T : MonoPopup
    {
      if (!_popupsMap.TryGetValue(typeof(T), out ComponentReference<MonoPopup> reference))
        throw new KeyNotFoundException($"Window of type {typeof(T).Name.Red()} is not registered in the windows map.");
      
      T prefab = (await _assetProvider.LoadAsync<GameObject>(reference)).GetComponent<T>();
      return InstantiateAndInject(prefab, popupRoot);
    }
    
    private T InstantiateAndInject<T>(T prefab, Transform popupRoot) where T : MonoPopup
    {
      T instance = Object.Instantiate(prefab, popupRoot);
      GameObjectInjector.InjectRecursive(instance.gameObject, _provider.Container);
      return instance;
    }
  }
}