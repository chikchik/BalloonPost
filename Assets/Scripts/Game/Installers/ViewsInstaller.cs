using Gameson.BalloonPost.Game.Levels;
using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.Game.Installers
{
    internal sealed class ViewsInstaller : MonoInstaller
    {
        [SerializeField] private PostalBalloon _balloonPrefab;

        public override void InstallBindings() => Container.BindInstance(_balloonPrefab);
    }
}
