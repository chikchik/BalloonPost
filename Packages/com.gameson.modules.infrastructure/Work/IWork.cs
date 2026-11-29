using System.Threading.Tasks;
using Cysharp.Threading.Tasks;

namespace Gameson
{
    public interface IWork
    {
        UniTask Run();
    }
}