using Gameson.BalloonPost.App;
using Gameson.BalloonPost.Game.Levels;

namespace Gameson.BalloonPost.Game
{
    internal sealed class GameLoader : IGameLoader
    {
        private readonly GameInitializer _initializer;
        private readonly LevelFlow _flow;

        public GameLoader(GameInitializer initializer, LevelFlow flow)
        {
            _initializer = initializer;
            _flow = flow;
        }

        public void Load(int levelNumber) => _initializer.Init(levelNumber);
        public void Start() => _flow.Ready();
    }
}
