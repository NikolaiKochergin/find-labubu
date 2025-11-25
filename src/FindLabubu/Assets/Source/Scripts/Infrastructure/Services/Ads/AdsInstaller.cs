using Reflex.Core;
using UnityEngine.Scripting;

namespace Source.Scripts.Infrastructure.Services.Ads
{
  [Preserve]
  public class AdsInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder)
    {
      builder
#if !UNITY_EDITOR
        .AddSingleton(typeof(YandexAdsService), typeof(IAdsService))
#else
        .AddSingleton(typeof(EditorAdsService), typeof(IAdsService))
#endif
        ;
    }
  }
}