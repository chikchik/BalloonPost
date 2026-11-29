using UnityEngine;

namespace Gameson.BalloonPost.Shared.Levels
{
    public sealed class LevelLayout : MonoBehaviour
    {
        public const int MaxLetters = 3;

        [Tooltip("World position where the balloon starts.")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Collider2D _deliveryZone;

        public Transform SpawnPoint => _spawnPoint;
        public Collider2D DeliveryZone => _deliveryZone;
        public int LetterCount => GetComponentsInChildren<LetterPickup>().Length;

        public bool TryValidate(out int letterCount, out string error)
        {
            letterCount = LetterCount;

            if (!IsActivePartOfLevel(_spawnPoint))
                error = "Укажите точку старта внутри префаба уровня.";
            else if (_deliveryZone == null || !IsActivePartOfLevel(_deliveryZone.transform) ||
                     !_deliveryZone.enabled || !_deliveryZone.isTrigger)
                error = "Укажите активную триггерную зону доставки внутри префаба уровня.";
            else if (letterCount > MaxLetters)
                error = $"На маршруте {letterCount} писем. Можно разместить до {MaxLetters}.";
            else
                error = null;

            return error == null;
        }

        private bool IsActivePartOfLevel(Transform part)
        {
            // Prefab assets have no active scene, so inspect the hierarchy up to the level root.
            for (; part != null && part.gameObject.activeSelf; part = part.parent)
            {
                if (part == transform)
                    return true;
            }

            return false;
        }

        private void OnDrawGizmosSelected()
        {
            if (_spawnPoint == null)
                return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(_spawnPoint.position, 0.2f);
            Gizmos.DrawRay(_spawnPoint.position, Vector3.up);
        }
    }
}
