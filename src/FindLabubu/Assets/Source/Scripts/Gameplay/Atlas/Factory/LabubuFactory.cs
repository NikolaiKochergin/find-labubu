using System.Collections.Generic;
using Source.Scripts.Gameplay.Atlas.Behaviours;

namespace Source.Scripts.Gameplay.Atlas.Factory
{
  public class LabubuFactory
  {
    private readonly IReadOnlyDictionary<string, Labubu> _labubuSceneBindings;

    public LabubuFactory(LabubuSceneBindings labubuSceneBindings)
    {
      _labubuSceneBindings = labubuSceneBindings.Bindings;
    }

    public Labubu CreateLabubu(string nameId) =>
      _labubuSceneBindings.GetValueOrDefault(nameId);
  }
}