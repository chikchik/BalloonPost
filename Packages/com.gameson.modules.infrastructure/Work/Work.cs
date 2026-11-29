using Cysharp.Threading.Tasks;

namespace Gameson
{
    public abstract class Work : DisposableBase, IWork
    {
        public abstract UniTask Run();
    }
}