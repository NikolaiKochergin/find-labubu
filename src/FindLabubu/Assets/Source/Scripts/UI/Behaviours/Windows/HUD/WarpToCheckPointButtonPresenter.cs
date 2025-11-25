using Source.Scripts.Gameplay.Player.Service;
using Source.Scripts.UI.Extensions;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace Source.Scripts.UI.Behaviours.Windows.HUD
{
  [Preserve]
  public class WarpToCheckPointButtonPresenter
  {
    private readonly PlayerCharacterService _player;
    private BonusButton _warpToCheckPoint;

    public WarpToCheckPointButtonPresenter(PlayerCharacterService player) => 
      _player = player;

    public void Setup(BonusButton warpToCheckPointButton) => 
      _warpToCheckPoint = warpToCheckPointButton;

    public void Enable() => 
      _warpToCheckPoint.Button.AddListener(OnWarpButtonClick);

    public void Disable() => 
      _warpToCheckPoint.Button.RemoveListener(OnWarpButtonClick);

    private void OnWarpButtonClick() => 
      _player.Warp(toCheckPoint: _player.CheckPoint.Value);
  }
}