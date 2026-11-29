using Gameson.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.BalloonPost.Game.UI
{
    public sealed class FlightHudView : UIView
    {
        [SerializeField] private TMP_Text _level;
        [SerializeField] private TMP_Text _letters;
        [SerializeField] private Button _launch;
        [SerializeField] private Button _retry;
        [SerializeField] private Button _menu;

        public Button LaunchButton => _launch;
        public Button RetryButton => _retry;
        public Button MenuButton => _menu;

        public void SetLevel(int number) => _level.text = $"Уровень {number}";
        public void SetLetters(int collected, int total) => _letters.text = $"Письма   {collected}/{total}";
        public void SetLaunchVisible(bool visible) => _launch.gameObject.SetActive(visible);
        public void SetVisible(bool visible) => gameObject.SetActive(visible);
    }
}
