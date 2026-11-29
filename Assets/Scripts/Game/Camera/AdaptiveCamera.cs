using UnityEngine;

namespace Gameson.BalloonPost.Game.Camera
{
    [ExecuteAlways]
    [RequireComponent(typeof(UnityEngine.Camera))]
    public sealed class AdaptiveCamera : MonoBehaviour
    {
        [Min(0.01f)]
        [SerializeField]
        private float _viewHeight = 16;

        [Min(0.01f)]
        [SerializeField]
        private float _minimumViewWidth = 9;

        private UnityEngine.Camera _camera;

        private void OnEnable()
        {
            _camera = GetComponent<UnityEngine.Camera>();
            UpdateProjection();
        }

        private void LateUpdate()
        {
            UpdateProjection();
        }

        private void UpdateProjection()
        {
            _camera.orthographic = true;
            _camera.orthographicSize = Mathf.Max(_viewHeight, _minimumViewWidth / _camera.aspect) * 0.5f;
        }
    }
}
