using UnityEngine;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    [RequireComponent(typeof(Image))]
    public class ImageAlphaHitTest : MonoBehaviour
    {
        [Range(0f, 1f)]
        [SerializeField] private float _alphaHitTestMinimumThreshold = 0.5f;

        private void Awake()
        {
            UpdateValue();
        }

        private void OnValidate()
        {
            UpdateValue();
        }

        private void UpdateValue()
        {
            GetComponent<Image>().alphaHitTestMinimumThreshold = _alphaHitTestMinimumThreshold;
        }
    }
}