using Gameson.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.BalloonPost.Game.UI
{
    public sealed class DeliveryWindow : UIWindow
    {
        [SerializeField] private TMP_Text _summary;
        [SerializeField] private Button _retry;
        [SerializeField] private Button _menu;

        public Button RetryButton => _retry;
        public Button MenuButton => _menu;

        public void SetResult(int number, int collected, int total)
        {
            _summary.SetText("Уровень {0}\nДоставлено писем: {1} из {2}", number, collected, total);
        }
    }
}
