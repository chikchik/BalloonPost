using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    public class UIMaskRaycastFilter : UIBehaviour, ICanvasRaycastFilter
    {
        [SerializeField] private Image[] _cutoutImages;

        public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
        {
            foreach (var cutoutImage in _cutoutImages)
            {
                if (!cutoutImage.gameObject.activeSelf)
                    continue;

                if (RectTransformUtility.RectangleContainsScreenPoint(cutoutImage.rectTransform, sp, eventCamera) &&
                    cutoutImage.IsRaycastLocationValid(sp, eventCamera))
                    return false;
            }

            return true;
        }
    }
}