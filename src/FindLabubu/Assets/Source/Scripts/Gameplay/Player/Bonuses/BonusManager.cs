using System;
using System.Collections.Generic;
using System.Linq;
using Reflex.Attributes;
using Reflex.Injectors;
using Source.Scripts.Infrastructure.Services.Injection;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Bonuses
{
  public class BonusManager : MonoBehaviour
  {
    [SerializeReference] private List<BonusBase> _bonuses = new();

    [Inject]
    private void Construct(SceneContainerProvider provider)
    {
      foreach (BonusBase bonus in _bonuses) 
        AttributeInjector.Inject(bonus, provider.Container);
    }

    private void OnDestroy()
    {
      foreach (BonusBase bonus in _bonuses)
      {
        if (bonus is IDisposable disposable)
          disposable.Dispose();
      }
    }

    public void Update()
    {
      foreach (BonusBase bonus in _bonuses) 
        bonus.Tick();
    }

    public T GetBonus<T>() where T : BonusBase => 
      _bonuses.FirstOrDefault(b => b.GetType() == typeof(T)) as T;
  }
}