using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameson.BalloonPost.App.UI
{
    internal sealed class LevelSelectionPresenter : BaseUIWindowPresenter<LevelSelectionWindow>
    {
        private readonly LevelsService _levels;
        private readonly List<LevelTileView> _tiles = new();

        public event Action<int> Selected;

        public LevelSelectionPresenter(LevelSelectionWindow view, LevelsService levels) : base(view) => _levels = levels;

        public void Prepare()
        {
            for (int number = 1; number <= _levels.Count; number++)
            {
                var tile = View.AddTile(number);
                tile.Selected += Select;
                _tiles.Add(tile);
            }
            View.FitToLevels(_tiles.Count);
        }

        public void Show(string error = null)
        {
            for (int i = 0; i < _tiles.Count; i++)
            {
                int number = i + 1;
                var layout = _levels.GetLevel(number).LevelPrefab;
                int total = layout != null ? layout.LetterCount : 0;
                _tiles[i].SetProgress(_levels.IsUnlocked(number), Mathf.Clamp(_levels.BestLetters(number), 0, total), total);
            }
            View.SetMessage(_tiles.Count == 0 ? "Список уровней пока пуст." : error);
            Open();
        }

        private void Select(int number) => Selected?.Invoke(number);

        protected override void OnDispose()
        {
            foreach (var tile in _tiles)
                tile.Selected -= Select;
            base.OnDispose();
        }
    }
}
