using Godot;
using System;

namespace PlantGrower
{
    public partial class CameraController : Camera2D
    {
        private bool _isDragging = false;
        private Vector2 _dragStart;
        private Vector2 _cameraStart;
        
        private float _minZoom = 0.5f;
        private float _maxZoom = 2.0f;
        private float _zoomSpeed = 0.1f;
        private float _currentZoom = 1.0f;

        public override void _Ready()
        {
            Zoom = new Vector2(_currentZoom, _currentZoom);
        }

        public override void _Input(InputEvent @event)
        {
            if (@event is InputEventScreenTouch touchEvent)
            {
                HandleTouch(touchEvent);
            }
            else if (@event is InputEventScreenDrag dragEvent)
            {
                HandleDrag(dragEvent);
            }
            else if (@event is InputEventMagnifyGesture magnifyEvent)
            {
                HandleZoom(magnifyEvent.Factor);
            }
        }

        private void HandleTouch(InputEventScreenTouch touch)
        {
            if (touch.Index == 0)
            {
                if (touch.Pressed)
                {
                    _isDragging = true;
                    _dragStart = touch.Position;
                    _cameraStart = Position;
                }
                else
                {
                    _isDragging = false;
                }
            }
        }

        private void HandleDrag(InputEventScreenDrag drag)
        {
            if (_isDragging && drag.Index == 0)
            {
                var dragDelta = _dragStart - drag.Position;
                Position = _cameraStart + dragDelta / _currentZoom;
            }
        }

        private void HandleZoom(float factor)
        {
            _currentZoom *= factor;
            _currentZoom = Mathf.Clamp(_currentZoom, _minZoom, _maxZoom);
            Zoom = new Vector2(_currentZoom, _currentZoom);
        }

        public void CenterOnPosition(Vector2 position)
        {
            Position = position;
        }

        public void CenterOnGridPosition(Vector2I gridPos)
        {
            var worldPos = new Vector2(
                gridPos.X * GameConstants.TileSize,
                gridPos.Y * GameConstants.TileSize
            );
            CenterOnPosition(worldPos);
        }

        public Vector2 GetScreenToWorldPosition(Vector2 screenPos)
        {
            var viewportSize = GetViewportRect().Size;
            var cameraPos = Position;
            
            var worldPos = screenPos - viewportSize / 2 + cameraPos * Zoom.X;
            return worldPos / Zoom.X;
        }

        public void SetZoom(float zoomLevel)
        {
            _currentZoom = Mathf.Clamp(zoomLevel, _minZoom, _maxZoom);
            Zoom = new Vector2(_currentZoom, _currentZoom);
        }
    }
}
