using UnityEngine;

namespace Gameson.BalloonPost.Shared.Levels
{
    [RequireComponent(typeof(CircleCollider2D))]
    public sealed class LetterPickup : MonoBehaviour
    {
        private void Reset()
        {
            GetComponent<CircleCollider2D>().isTrigger = true;
        }

        public bool TryCollect()
        {
            if (!isActiveAndEnabled)
                return false;

            gameObject.SetActive(false);
            return true;
        }
    }
}
