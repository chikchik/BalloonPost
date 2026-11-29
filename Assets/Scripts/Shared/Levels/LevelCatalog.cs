using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameson.BalloonPost.Shared.Levels
{
    [CreateAssetMenu(menuName = "Balloon Post/Level Catalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        [SerializeField] private LevelConfig[] _levels = Array.Empty<LevelConfig>();

        public IReadOnlyList<LevelConfig> Levels => _levels;
    }
}
