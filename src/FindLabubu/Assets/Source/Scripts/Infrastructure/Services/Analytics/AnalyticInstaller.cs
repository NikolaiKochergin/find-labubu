using System;
using System.Collections.Generic;
using Reflex.Core;
using UnityEngine;
using UnityEngine.Scripting;

namespace Source.Scripts.Infrastructure.Services.Analytics
{
  [Preserve]
  [Serializable]
  public class AnalyticInstaller : IInstaller
  {
    [SerializeReference] private List<IAnalytic> _analytics = new();
    
    public void InstallBindings(ContainerBuilder builder) =>
      BindAnalytics(builder)
        .AddSingleton(typeof(AnalyticService), typeof(IAnalyticService));

    private ContainerBuilder BindAnalytics(ContainerBuilder builder)
    {
      foreach (IAnalytic analytic in _analytics)
        switch (analytic)
        {
          case DebugAnalytic:
#if FOR_DEBUGGING || UNITY_EDITOR
            builder.AddSingleton(typeof(DebugAnalytic), typeof(IAnalytic));
#endif
            break;
          case YandexMetrikaAnalytic:
#if !UNITY_EDITOR
            builder.AddSingleton(typeof(YandexMetrikaAnalytic), typeof(IAnalytic));
#endif
            break;
          default:
            builder.AddSingleton(analytic.GetType(), typeof(IAnalytic));
            break;
        }
      return builder;
    }
  }
}