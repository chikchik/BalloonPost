using Gameson.BalloonPost.App.UI;

namespace Gameson.BalloonPost.App
{
    internal sealed class AppLoader
    {
        private readonly LevelsService _levels;
        private readonly LevelSelectionPresenter _selection;

        public AppLoader(LevelsService levels, LevelSelectionPresenter selection)
        {
            _levels = levels;
            _selection = selection;
        }

        public void Load()
        {
            _levels.Load();
            _selection.Prepare();
        }
    }
}
