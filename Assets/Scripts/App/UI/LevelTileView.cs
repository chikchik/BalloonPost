using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.BalloonPost.App.UI
{
    public sealed class LevelTileView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _number;
        [SerializeField] private TMP_Text _score;
        [SerializeField] private GameObject _padlock;
        [SerializeField] private Color _availableText = Color.white;
        [SerializeField] private Color _lockedText = Color.gray;

        private int _levelNumber;
        public event Action<int> Selected;

        public void SetNumber(int number)
        {
            _levelNumber = number;
            _number.text = number.ToString();
        }

        public void SetProgress(bool unlocked, int best, int total)
        {
            _button.interactable = unlocked;
            _padlock.SetActive(!unlocked);
            _number.color = _score.color = unlocked ? _availableText : _lockedText;
            _score.text = $"{best}/{total}";
        }

        private void OnEnable() => _button.onClick.AddListener(Select);
        private void OnDisable() => _button.onClick.RemoveListener(Select);
        private void Select() => Selected?.Invoke(_levelNumber);
    }
}
