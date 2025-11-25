using System;
using Source.Scripts.Common;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Source.Scripts.Gameplay.Input.Behaviours
{
    public class TouchLookInput : RayCastTarget, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
    {
        [SerializeField] private bool _invertX;
        [SerializeField] private bool _invertY;
        
        private int _pointerId = int.MinValue;
        private Vector2 _delta = Vector2.zero;
        private bool _wasMovedThisFrame;
        
        public bool IsPerform => _pointerId != int.MinValue;

        public Vector2 Delta
        {
            get => new(_invertX ? -_delta.x : _delta.x, _invertY ? -_delta.y : _delta.y);
            private set
            {
                if(value == _delta) return;
                _delta = value;
                DeltaChanged?.Invoke();
            }
        }
        
        public event Action DeltaChanged;

        public void OnPointerDown(PointerEventData eventData)
        {
            if(_pointerId != int.MinValue)
                return;
            
            _pointerId = eventData.pointerId;
            // Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            if(eventData.pointerId != _pointerId) 
                return;
            
            Delta = eventData.delta / canvas.scaleFactor;
            _wasMovedThisFrame = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if(eventData.pointerId != _pointerId)
                return;
            
            _pointerId = int.MinValue;
            Delta = Vector2.zero;
            // Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void LateUpdate()
        {
            if(_pointerId != int.MinValue && !_wasMovedThisFrame)
                Delta = Vector2.zero;

            _wasMovedThisFrame = false;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            // Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _wasMovedThisFrame = false;
            _pointerId = int.MinValue;
        }
    }
}