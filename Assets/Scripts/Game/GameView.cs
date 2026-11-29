using UnityEngine;

namespace Gameson.BalloonPost.Game
{
    public sealed class GameView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera _camera;
        public UnityEngine.Camera Camera => _camera;
    }
}
