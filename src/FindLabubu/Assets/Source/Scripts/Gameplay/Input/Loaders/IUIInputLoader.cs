using Cysharp.Threading.Tasks;
using Source.Scripts.Gameplay.Input.Behaviours;

namespace Source.Scripts.Gameplay.Input.Loaders
{
  public interface IUIInputLoader
  {
    UniTask<UIInput> LoadAsync();
    void Unload();
  }
}