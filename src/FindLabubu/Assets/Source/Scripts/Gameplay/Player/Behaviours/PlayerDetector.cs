using System;
using UnityEngine;

namespace Source.Scripts.Gameplay.Player.Behaviours
{
  [RequireComponent(typeof(Collider))]
  public class PlayerDetector : MonoBehaviour
  {
    [SerializeField] private Collider _collider;
    
    public event Action<Collider> OnPlayerEnter;
    public event Action<Collider> OnPlayerExit;
    public bool Enabled { get => _collider.enabled; set => _collider.enabled = value; }

    private void OnTriggerEnter(Collider other) => 
      OnPlayerEnter?.Invoke(other);

    private void OnTriggerExit(Collider other) => 
      OnPlayerExit?.Invoke(other);

#if UNITY_EDITOR
    private void Reset() => 
      _collider = GetComponent<Collider>();

    private void OnDrawGizmos()
    {
      if (_collider == null)
      {
        return;
      }
      Gizmos.color = Color.yellow;
      Gizmos.matrix = transform.localToWorldMatrix;
      switch (_collider)
      {
        case BoxCollider boxCollider:
          Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
          break;
        case SphereCollider sphereCollider:
          Gizmos.DrawWireSphere(sphereCollider.center, sphereCollider.radius);
          break;
        case CapsuleCollider capsuleCollider:
          Vector3 center = capsuleCollider.center;
          float radius = capsuleCollider.radius;
          float height = capsuleCollider.height;
          Vector3 topSphereCenter = center + Vector3.up * (height / 2 - radius);
          Vector3 bottomSphereCenter = center - Vector3.up * (height / 2 - radius);
          Gizmos.DrawWireSphere(topSphereCenter, radius);
          Gizmos.DrawWireSphere(bottomSphereCenter, radius);
          Gizmos.DrawLine(topSphereCenter + Vector3.right * radius, bottomSphereCenter + Vector3.right * radius);
          Gizmos.DrawLine(topSphereCenter - Vector3.right * radius, bottomSphereCenter - Vector3.right * radius);
          Gizmos.DrawLine(topSphereCenter + Vector3.forward * radius, bottomSphereCenter + Vector3.forward * radius);
          Gizmos.DrawLine(topSphereCenter - Vector3.forward * radius, bottomSphereCenter - Vector3.forward * radius);
          break;
        case MeshCollider meshCollider:
          if (meshCollider.sharedMesh != null) 
            Gizmos.DrawWireMesh(meshCollider.sharedMesh);
          break;
        default:
          Debug.LogWarning($"Gizmo drawing for collider type {_collider.GetType().Name} is not implemented.");
          Gizmos.DrawWireCube(_collider.bounds.center - transform.position, _collider.bounds.size);
          break;
      }
    }
#endif
  }
}