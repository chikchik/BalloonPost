using UnityEngine;

namespace Gameson.BalloonPost.Game
{
    [CreateAssetMenu(menuName = "Balloon Post/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        private const float MinimumAscentSpeed = 0.01f;

        [Tooltip("Upward speed at launch and in unobstructed flight, in world units per second.")]
        [Min(MinimumAscentSpeed)]
        [SerializeField] private float _ascentSpeed = 2.5f;

        [Tooltip("Continuous upward force in newtons. Stronger lift restores ascent faster after an obstruction.")]
        [Min(0.01f)]
        [SerializeField] private float _liftForce = 1.3f;

        [Tooltip("Radius of the player's digging brush, in world units.")]
        [Min(0.05f)]
        [SerializeField] private float _digRadius = 0.85f;

        public float AscentSpeed => Mathf.Max(MinimumAscentSpeed, _ascentSpeed);
        public float LiftForce => _liftForce;
        public float DigRadius => Mathf.Max(0.05f, _digRadius);
    }
}
