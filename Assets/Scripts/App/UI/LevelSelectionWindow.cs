using Gameson.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.BalloonPost.App.UI
{
    public sealed class LevelSelectionWindow : UIWindow
    {
        [SerializeField] private LevelTileView _tilePrefab;
        [SerializeField] private GridLayoutGroup _grid;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private RectTransform _scrollArea;
        [SerializeField, Min(1)] private int _maxVisibleRows = 3;
        [SerializeField] private TMP_Text _message;

        public LevelTileView AddTile(int number)
        {
            var tile = Instantiate(_tilePrefab, _grid.transform);
            tile.SetNumber(number);
            return tile;
        }

        public void FitToLevels(int count)
        {
            int rows = Mathf.Clamp(Mathf.CeilToInt((float)count / _grid.constraintCount), 1, _maxVisibleRows);
            float gridHeight = rows * _grid.cellSize.y + (rows - 1) * _grid.spacing.y + _grid.padding.vertical;
            float margins = _scrollArea.offsetMin.y - _scrollArea.offsetMax.y;
            _panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, gridHeight + margins);
        }

        public void SetMessage(string message)
        {
            _message.text = message;
            _message.gameObject.SetActive(!string.IsNullOrEmpty(message));
        }
    }
}
