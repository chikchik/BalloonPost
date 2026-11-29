using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Gameson.BalloonPost.App.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Object = UnityEngine.Object;

namespace Gameson.BalloonPost.App
{
    public interface IAppStates
    {
        void RestartLevel();
        void ReturnToMenu();
    }

    internal sealed class AppStates : DisposableBase, IAppStates, IInitializable
    {
        private readonly DiContainer _container;
        private readonly AppLoader _loader;
        private readonly LevelsService _levels;
        private readonly LevelSelectionPresenter _menu;
        private readonly ScreenTransitionPresenter _screen;
        private GameObjectContext _gameContext;
        private CancellationTokenSource _transition;
        private string _mainScenePath;
        private int _number;

        public AppStates(DiContainer container, AppLoader loader, LevelsService levels,
            LevelSelectionPresenter menu, ScreenTransitionPresenter screen)
        {
            _container = container;
            _loader = loader;
            _levels = levels;
            _menu = menu;
            _screen = screen;
        }

        public void Initialize()
        {
            _mainScenePath = SceneManager.GetActiveScene().path;
            SceneManager.sceneLoaded += OnSceneLoaded;
            _menu.Selected += Select;
            Transition(0, launching: true).Forget();
        }

        private void Select(int number)
        {
            if (_transition == null && _number == 0 && _levels.IsUnlocked(number))
                Transition(number).Forget();
        }

        public void RestartLevel()
        {
            if (_transition == null && _number != 0)
                Transition(_number).Forget();
        }

        public void ReturnToMenu()
        {
            if (_transition == null && _number != 0)
                Transition(0).Forget();
        }

        private async UniTask Transition(int number, bool launching = false)
        {
            using var transition = CancellationTokenSource.CreateLinkedTokenSource(DisposeCancellationToken);
            _transition = transition;
            var token = transition.Token;
            try
            {
                if (launching)
                {
                    _screen.CoverImmediately();
                    _loader.Load();
                }
                else
                {
                    await _screen.Cover(token);
                }

                if (_gameContext != null)
                {
                    DestroyGameContext();
                    await UniTask.NextFrame(cancellationToken: token);
                }

                IGameLoader game = null;
                _number = number;
                if (number == 0)
                {
                    _menu.Show();
                }
                else
                {
                    _menu.Close();
                    _gameContext = _container.InstantiatePrefabResourceForComponent<GameObjectContext>("GameContext");
                    game = _gameContext.Container.Resolve<IGameLoader>();
                    game.Load(number);
                }

                await _screen.Reveal(token);
                game?.Start();
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                DestroyGameContext();
                _number = 0;
                _screen.Hide();
                _menu.Show(exception.Message);
            }
            finally
            {
                if (_transition == transition)
                    _transition = null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single || scene.path != _mainScenePath)
                return;

            _transition?.Cancel();
            DestroyGameContext();
            _number = 0;
            _screen.Hide();
            _menu.Show();
        }

        private void DestroyGameContext()
        {
            if (_gameContext != null)
            {
                _gameContext.gameObject.SetActive(false);
                Object.Destroy(_gameContext.gameObject);
            }
            _gameContext = null;
        }

        protected override void OnDispose()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            _menu.Selected -= Select;
            DestroyGameContext();
            base.OnDispose();
        }
    }
}
