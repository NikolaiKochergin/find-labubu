using Cysharp.Threading.Tasks;

namespace Source.Scripts.Infrastructure.Lifecycle
{
  public interface IInitializable
  {
    public UniTask Initialize();
  }
}