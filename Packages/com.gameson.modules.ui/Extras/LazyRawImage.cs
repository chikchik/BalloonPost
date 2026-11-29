using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    public class LazyRawImage : MonoBehaviour
    {
        [SerializeField] private RawImage _image;
        [SerializeField] private AspectRatioFitter _aspectRatioFitter;
        [SerializeField] private GameObject _loadingIndicator;
        [SerializeField] private GameObject _placeHolder;

        private Task _task;

        public RawImage Image => _image;

        public async void LoadImage(Task<Texture2D> task)
        {
            _image.gameObject.SetActive(false);

            if (_placeHolder != null)
                _placeHolder.SetActive(true);

            if (_loadingIndicator != null)
                _loadingIndicator.SetActive(true);

            _task = task;

            await task;

            if (task != _task)
                return;

            if (_image != null)
            {
                var texture = task.Result;
                if (texture != null)
                {
                    if (_placeHolder != null)
                        _placeHolder.SetActive(false);

                    _image.texture = texture;
                    _image.gameObject.SetActive(true);

                    if (_aspectRatioFitter == null)
                        _aspectRatioFitter = _image.GetComponent<AspectRatioFitter>();

                    if (_aspectRatioFitter != null)
                        _aspectRatioFitter.aspectRatio = (float)texture.width / texture.height;

                    if (_loadingIndicator != null)
                        _loadingIndicator.SetActive(false);
                }
            }
            else
            {
                if (_loadingIndicator != null)
                    _loadingIndicator.SetActive(false);
            }

            _task = null;
        }
    }
}