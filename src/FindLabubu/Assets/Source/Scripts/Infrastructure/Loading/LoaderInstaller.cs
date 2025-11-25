using Reflex.Core;
using UnityEngine.Scripting;

namespace Source.Scripts.Infrastructure.Loading
{
  [Preserve]
  public class LoaderInstaller : IInstaller
  {
    public void InstallBindings(ContainerBuilder builder) =>
      builder
        .AddSingleton(typeof(Loader));
  }
}