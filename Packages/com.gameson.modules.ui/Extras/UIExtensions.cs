using UnityEngine;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    public static class UIExtensions
    {
        public static void SetAlpha(this MaskableGraphic maskableGraphic, float alpha)
        {
            Color color = maskableGraphic.color;
            color.a = alpha;
            maskableGraphic.color = color;
        }
    }
}