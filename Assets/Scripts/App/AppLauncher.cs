using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.App
{
    public sealed class AppLauncher : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;
            ProjectContext.Instance.EnsureIsInitialized();
        }
    }
}
