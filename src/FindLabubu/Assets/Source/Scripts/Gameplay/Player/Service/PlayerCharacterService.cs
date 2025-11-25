using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Source.Scripts.Common;
using Source.Scripts.Common.ObservableBinding;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Gameplay.Player.Behaviours;
using Source.Scripts.Gameplay.Respawn;
using Source.Scripts.Infrastructure.AssetManagement;
using Source.Scripts.Infrastructure.Lifecycle;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Service
{
  public sealed class PlayerCharacterService : IPausable
  {
    private readonly AtlasService _atlas;
    private readonly IAssetProvider _assetProvider;
    private readonly IReadOnlyDictionary<int, CheckPoint> _checkPoints;
    private readonly ObservableValue<string> _skinName = new();
    private readonly ObservableValue<CheckPoint> _checkPoint = new();
    private readonly ObservableValue<Action<Vector3, Quaternion>> _warpAction;
    private readonly ObservableValue<Action<GameObject>> _setSkinAction;
    private readonly PlayerCharacter _playerCharacter;

    public PlayerCharacterService(
      PlayerCharacter playerCharacter, 
      AtlasService atlas, 
      CheckPointSceneBindings checkPoint,
      IAssetProvider  assetProvider)
    {
      _playerCharacter = playerCharacter;
      _atlas = atlas;
      _checkPoints = checkPoint.Bindings;
      _assetProvider = assetProvider;

      _warpAction = playerCharacter.Character.GetObservable<Action<Vector3, Quaternion>>(CharacterAPI.Warp);
      _setSkinAction = playerCharacter.Character.GetObservable<Action<GameObject>>(CharacterAPI.SetSkin);
    }
    
    public IObservableValue<string> SkinName => _skinName;
    public IObservableValue<CheckPoint> CheckPoint => _checkPoint;

    public void Setup(string playerSkinNameId, int checkPointId)
    {
      SetCharacterSkin(playerSkinNameId).Forget();
      if(!_checkPoints.TryGetValue(checkPointId, out CheckPoint checkPoint))
        return;

      _checkPoint.Value = checkPoint;
      foreach (CheckPoint point in _checkPoints.Values) 
        point.Setup();
      
      Warp(toCheckPoint: checkPoint);
    }
    
    public void OnPause() => 
      _playerCharacter.gameObject.SetActive(false);

    public void OnResume() => 
      _playerCharacter.gameObject.SetActive(true);

    public async UniTaskVoid SetCharacterSkin(string skinNameId)
    {
      if(skinNameId == _skinName.Value || !_atlas.TryGetModel(skinNameId, out ILabubuModel model))
        return;
      
      _skinName.Value = skinNameId;

      GameObject characterSkin = await _assetProvider.LoadAsync<GameObject>(model.Config.Reference);
      _setSkinAction.Value?.Invoke(characterSkin);
    }

    public void SetCheckPoint(CheckPoint checkPoint) => 
      _checkPoint.Value = checkPoint;

    public void Warp(CheckPoint toCheckPoint) => 
      _warpAction.Value?.Invoke(toCheckPoint.Position, toCheckPoint.Rotation);
  }
}