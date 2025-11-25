using System;
using Source.Scripts.Utils.SmartDebug;
using UnityEngine;

namespace Source.Scripts.ForDebug
{
  public class TestCollision : MonoBehaviour
  {
    private void OnCollisionEnter(Collision other)
    {
      Debug.Log("Collision Enter".Green());
    }

    private void OnCollisionExit(Collision other)
    {
      Debug.Log("Collision Exit".Red());
    }
  }
}