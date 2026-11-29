using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.App
{
    public sealed class AppLauncher : MonoBehaviour
    {
        private void Awake()
        {
            ProjectContext.Instance.EnsureIsInitialized();
        }
    }
}
