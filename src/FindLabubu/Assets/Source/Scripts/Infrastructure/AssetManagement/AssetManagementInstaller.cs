using Reflex.Core;
using Source.Scripts.Infrastructure.Lifecycle;
using UnityEngine.Scripting;

namespace Source.Scripts.Infrastructure.AssetManagement
{
  [Preserve]
  public class AssetManagementInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(typeof(LabeledAssetDownloadService), typeof(IAssetDownloadService))
        .AddSingleton(typeof(AssetProvider), typeof(IAssetProvider), typeof(ICleanable))
        .AddSingleton(typeof(AssetLoadReporter), typeof(IAssetLoadReporter));
  }
}