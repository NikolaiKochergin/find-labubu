using System.Collections.Generic;
using Reflex.Attributes;
using Reflex.Injectors;
using Source.Scripts.Common.Extensions;
using Source.Scripts.Gameplay.Input.Service;
using Source.Scripts.Gameplay.Meta.Service;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Infrastructure.Loading;
using Source.Scripts.Infrastructure.Loading.Steps;
using Source.Scripts.Infrastructure.Services.Injection;
using Source.Scripts.Infrastructure.Services.SaveLoad;
using Source.Scripts.UI.Service;
using UnityEngine;

namespace Source.Scripts.Gameplay.Meta.Behaviours
{
  public class NextLevelTrigger : MonoBehaviour
  {
    [SerializeField] private PlayerDetector _detector;
    
    [SerializeReference] 
    private List<LoadingStep> _loadingOrder = new();

    private Loader _loader;
    private UIService _ui;
    private IInputService _input;
    private MetaDataService _metaData;
    private GameSaveLoader _saveLoader;

    [Inject]
    private void Construct(
      SceneContainerProvider provider, 
      Loader loader, 
      UIService ui,
      IInputService input,
      MetaDataService metaData,
      GameSaveLoader saveLoader)
    {
      _saveLoader = saveLoader;
      _metaData = metaData;
      _ui = ui;
      _loader = loader;
      _input = input;
      
      foreach (LoadingStep step in _loadingOrder) 
        AttributeInjector.Inject(step, provider.Container);
    }

    private void OnEnable() => 
      _detector.OnPlayerEnter += OnPlayerDetected;

    private void OnDisable() => 
      _detector.OnPlayerEnter -= OnPlayerDetected;

    private void OnPlayerDetected(Collider _)
    {
      if (!_loadingOrder.TryGetFirst(s => s is LoadSceneStep, out LoadingStep step))
      {
        Debug.LogError($"Loading order doesn't contain {nameof(LoadSceneStep)}");
        return;
      }
      
      _metaData.SetCurrentLevelName((step as LoadSceneStep)?.SceneName);
      _saveLoader.Save();
      
      _input.DisablePlayerInput();
      _ui.CloseAllWindows();
      _loader.Load(_loadingOrder);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
      foreach (LoadingStep step in _loadingOrder) 
        step.ValidateInEditor();
    }
#endif
  }
}