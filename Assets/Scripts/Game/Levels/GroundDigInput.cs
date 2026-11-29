using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Gameson.BalloonPost.Game.Levels
{
    internal sealed class GroundDigInput : MonoBehaviour
    {
        private readonly List<RaycastResult> _hits = new();
        private PointerEventData _pointerData;
        private SoftGround[] _patches;
        private UnityEngine.Camera _camera;
        private LevelFlow _flow;
        private float _radius;
        private Pointer _pointer;
        private int _touchId;
        private bool _overUIAtStart;
        private Vector2 _previous;

        public void Init(SoftGround[] patches, UnityEngine.Camera camera, LevelFlow flow, float radius)
        {
            _patches = patches;
            _camera = camera;
            _flow = flow;
            _radius = radius;
        }

        private void Update()
        {
            if (_flow?.State != FlightState.Ready)
            {
                _pointer = null;
                return;
            }

            bool start = _pointer == null;
            if (start)
            {
                var touch = Touchscreen.current?.primaryTouch;
                if (touch != null && (touch.press.isPressed || touch.press.wasPressedThisFrame))
                {
                    _pointer = Touchscreen.current;
                    _touchId = touch.touchId.ReadValue();
                }
                else if (Mouse.current != null && (Mouse.current.leftButton.isPressed || Mouse.current.leftButton.wasPressedThisFrame))
                    _pointer = Mouse.current;
                else
                    return;
            }

            var contact = (_pointer as Touchscreen)?.primaryTouch;
            if (!_pointer.added || (contact != null && contact.touchId.ReadValue() != _touchId))
            {
                _pointer = null;
                return;
            }
            var press = contact?.press ?? ((Mouse)_pointer).leftButton;
            Vector2 screen = (contact?.position ?? _pointer.position).ReadValue();
            if (start)
                _overUIAtStart = OverUI(screen);
            if (!_overUIAtStart && (contact == null || contact.phase.ReadValue() != TouchPhase.Canceled))
            {
                var ray = _camera.ScreenPointToRay(screen);
                var plane = new Plane(Vector3.forward, _patches[0].transform.position);
                if (plane.Raycast(ray, out float distance))
                    Dig(ray.GetPoint(distance), start);
            }
            if (!press.isPressed)
                _pointer = null;
        }

        private void Dig(Vector2 point, bool start)
        {
            if (!start && point == _previous)
                return;
            foreach (var patch in _patches)
                patch.Stroke(start ? point : _previous, point, _radius, true);
            _previous = point;
        }

        private bool OverUI(Vector2 screen)
        {
            var events = EventSystem.current;
            if (events == null)
                return false;
            _pointerData ??= new PointerEventData(events);
            _pointerData.position = screen;
            events.RaycastAll(_pointerData, _hits);
            foreach (var hit in _hits)
                if (hit.module is GraphicRaycaster)
                    return true;
            return false;
        }
    }
}
