using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.App
{
    internal sealed class AppStartup : IInitializable
    {
        public void Initialize()
        {
            Application.targetFrameRate = 60;
        }
    }
}
