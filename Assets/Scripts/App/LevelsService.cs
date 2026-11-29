using System;
using System.Linq;
using Gameson.BalloonPost.Shared.Levels;
using UnityEngine;

namespace Gameson.BalloonPost.App
{
    public sealed class LevelsService
    {
        private readonly LevelCatalog _catalog;
        private LevelConfig[] _levels = Array.Empty<LevelConfig>();

        public int Count => _levels.Length;

        public LevelsService(LevelCatalog catalog) => _catalog = catalog;

        internal void Load() => _levels = _catalog.Levels.Where(config => config != null).ToArray();

        public LevelConfig GetLevel(int number) => _levels[number - 1];

        public bool IsUnlocked(int number) => number >= 1 && number <= Count &&
            (number == 1 || PlayerPrefs.HasKey(Key(number - 1)));

        public int BestLetters(int number) => PlayerPrefs.GetInt(Key(number), 0);

        public void Complete(int number, int letters)
        {
            string key = Key(number);
            if (letters <= PlayerPrefs.GetInt(key, -1))
                return;

            PlayerPrefs.SetInt(key, letters);
            PlayerPrefs.Save();
        }

        private static string Key(int number) => $"BalloonPost.Level.{number}.BestLetters";
    }
}
