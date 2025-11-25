using System;
using Reflex.Attributes;
using Source.Scripts.Gameplay.Player.Behaviours;

namespace Source.Scripts.Gameplay.Player.Bonuses
{
  [Serializable]
  public class LocatorBonus : BonusBase, IDisposable
  {
    private PlayerCharacter _player;
    private Locator _locator;

    [Inject]
    public void Setup(PlayerCharacter player)
    {
      _player = player;
      _locator = player.Locator;
      State.ValueChanged += OnStateChanged;
    }

    public void Dispose() => 
      State.ValueChanged -= OnStateChanged;

    private void OnStateChanged(BonusState bonusState)
    {
      if (bonusState != BonusState.Active)
      {
        _locator.Disable();
        return;
      }
      
      _locator.PointToNearest();
    }
  }
}