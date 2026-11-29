using UnityEngine;

namespace Gameson.BalloonPost.Shared.Levels
{
    [CreateAssetMenu(menuName = "Balloon Post/Level Config")]
    public sealed class LevelConfig : ScriptableObject
    {
        [SerializeField] private LevelLayout _levelPrefab;

        public LevelLayout LevelPrefab => _levelPrefab;
    }
}
