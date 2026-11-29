using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    public class LazyImage : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private GameObject _loadingIndicator;
        [SerializeField] private GameObject _placeHolder;

        private Task _task;

        public Image Image => _image;

        public async void LoadImage(Task<Sprite> task)
        {
            _image.gameObject.SetActive(false);

            if (_placeHolder != null)
                _placeHolder.SetActive(true);

            if (_loadingIndicator != null)
                _loadingIndicator.SetActive(true);

            _task = task;

            await task;

            if (_task != task)
                return;

            if (_image != null)
            {
                var sprite = task.Result;
                if (sprite != null)
                {
                    if (_placeHolder != null)
                        _placeHolder.SetActive(false);

                    _image.sprite = sprite;
                    _image.gameObject.SetActive(true);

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