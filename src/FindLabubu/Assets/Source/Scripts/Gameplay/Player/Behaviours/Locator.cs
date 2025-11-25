using Reflex.Attributes;
using Source.Scripts.Gameplay.Atlas.Service;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Behaviours
{
  public class Locator : MonoBehaviour
  {
    private LabubuModel _labubu;
    private AtlasService _atlas;

    [Inject]
    private void Construct(AtlasService atlas) => 
      _atlas = atlas;

    private void Awake()
    {
      enabled = false;
      Disable();
    }

    public void PointToNearest()
    {
      if (!TryGetNearest(out LabubuModel labubu))
      {
        enabled = false;
        Disable();
        ShowMessageAllFounded();
        return;
      }
      
      _labubu = labubu;
      enabled = true;
      gameObject.SetActive(true);
    }

    public void Disable() => 
      gameObject.SetActive(false);

    private void LateUpdate()
    {
      if (_labubu.IsCollected)
      {
        PointToNearest();
        return;
      }
      
      transform.LookAt(_labubu.Position, Vector3.up);
      Vector3 scale = transform.localScale;
      scale.z = Vector3.Distance(transform.position, _labubu.Position);
      transform.localScale = scale;
    }

    private void ShowMessageAllFounded()
    {
      Debug.Log("Showing message all founded".Red());
    }
    
    private bool TryGetNearest(out LabubuModel nearest)
    {
      nearest = null;
      
      if(_atlas.Count == 0)
        return false;
      
      float minSqrDistance = float.MaxValue;
      Vector3 playerPos = transform.position;

      foreach (LabubuModel model in _atlas.GetAll())
      {
        if(model.IsCollected)
          continue;
        
        float sqrDistance = (model.Position - playerPos).sqrMagnitude;
        if (sqrDistance >= minSqrDistance)
          continue;

        minSqrDistance = sqrDistance;
        nearest = model;
      }
      
      return nearest != null;
    }
  }
}