using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Sirenix.Utilities;
using Source.Scripts.Infrastructure.Loading.Steps;
using UnityEngine.AddressableAssets;

namespace Source.Scripts.Infrastructure.AssetManagement
{
  [Serializable]
  public sealed class InitializeAddressablesStep : LoadingStep
  {
    public InitializeAddressablesStep()
    {
      Description = "INIT_ADDR";
    }

    public override Func<Action<float>, UniTask> ActionAsync => Initialize;

    public override void Report(float value)
    {
      value = Progress + value/3f;
      base.Report(value);
    }

    private async UniTask Initialize(Action<float> onProgressUpdated)
    {
      OnProgressUpdated = onProgressUpdated;
      Report(0f);
      await Addressables.InitializeAsync().ToUniTask(progress: this);
      await UpdateCatalogsAsync();
    }
    
    private async UniTask UpdateCatalogsAsync()
    {
      List<string> catalogsToUpdate = await Addressables.CheckForCatalogUpdates().ToUniTask(progress: this);
      if (catalogsToUpdate.IsNullOrEmpty())
        return;

      await Addressables.UpdateCatalogs(catalogsToUpdate).ToUniTask(progress: this);
    }
  }
}