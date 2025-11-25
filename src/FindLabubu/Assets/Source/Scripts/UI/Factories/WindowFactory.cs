using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Reflex.Injectors;
using Source.Scripts.Infrastructure.AssetManagement;
using Source.Scripts.Infrastructure.Services.Injection;
using Source.Scripts.Infrastructure.Services.StaticData.References;
using Source.Scripts.UI.Behaviours.Windows;
using Source.Scripts.UI.Configs;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Source.Scripts.UI.Factories
{
  public class WindowFactory
  {
    private readonly SceneContainerProvider _provider;
    private readonly IAssetProvider _assetProvider;
    private readonly IReadOnlyDictionary<Type, ComponentReference<MonoWindow>> _windowsMap;

    public WindowFactory(SceneContainerProvider provider, UIConfig config, IAssetProvider assetProvider)
    {
      _provider = provider;
      _assetProvider = assetProvider;
      _windowsMap = config.Windows;
    }

    public async UniTask<T> Create<T>(Transform windowRoot) where T : MonoWindow
    {
      if (!_windowsMap.TryGetValue(typeof(T), out ComponentReference<MonoWindow> reference))
        throw new KeyNotFoundException($"Window of type {typeof(T).Name.Red()} is not registered in the windows map.");
      
      T prefab = (await _assetProvider.LoadAsync<GameObject>(reference)).GetComponent<T>();
      return InstantiateAndInject(prefab, windowRoot);
    }
    
    private T InstantiateAndInject<T>(T prefab, Transform windowRoot) where T : MonoWindow
    {
      T instance = Object.Instantiate(prefab, windowRoot);
      GameObjectInjector.InjectRecursive(instance.gameObject, _provider.Container);
      return instance;
    }
  }
}