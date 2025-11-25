using Source.Scripts.Infrastructure.Services.Injection;

namespace Source.Scripts.UI.Factories
{
  public class PresentersFactory
  {
    private readonly SceneContainerProvider _provider;

    public PresentersFactory(SceneContainerProvider provider) => 
      _provider = provider;

    public T Create<T>() where T : class => 
      _provider.Container.Construct<T>();
  }
}