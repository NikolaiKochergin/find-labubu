using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Source.Scripts.Gameplay.Input.Service
{
  public interface IInputService
  {
    Vector2 LookDirection { get; }
    Vector2 MoveDirection { get; }
    event Action JumpPressed;
    UniTaskVoid EnablePlayerInput();
    void DisablePlayerInput();
  }
}