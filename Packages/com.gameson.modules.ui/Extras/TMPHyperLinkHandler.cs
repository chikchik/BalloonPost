using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Gameson.UI.Extras
{
    [RequireComponent(typeof(TMP_Text))]
    public class TMPHyperLinkHandler : MonoBehaviour, IPointerClickHandler, IPointerDownHandler
    {
        [SerializeField]
        private TMP_Text _text;

        public void OnPointerClick(PointerEventData eventData)
        {
            var linkIndex = TMP_TextUtilities.FindIntersectingLink(_text, eventData.position, eventData.enterEventCamera);
            if (linkIndex == -1) return;

            var linkInfo = _text.textInfo.linkInfo[linkIndex];

#if UNITY_WEBGL && !UNITY_EDITOR
            OpenWindow(linkInfo.GetLinkID());
#else
            Application.OpenURL(linkInfo.GetLinkID());
#endif
        }

        // without IPointerDownHandler not worked event IPointerClickHandler
        public void OnPointerDown(PointerEventData eventData)
        {
        }

#if UNITY_WEBGL

        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void OpenWindow(string url);

#endif
    }
}
