// PORTED_CLASS: Framework.Legacy.Core.Awaiter.IAwaiter`1
namespace Framework.Legacy.Core.Awaiter
{
    [global::System.Runtime.CompilerServices.AsyncMethodBuilder(typeof(global::Framework.Legacy.Core.AsyncBuilder.AsyncBuilder<>))]
    public interface IAwaiter<out T> : global::System.Runtime.CompilerServices.INotifyCompletion
    {
        bool IsCompleted { get; }
        T GetResult();
        global::Framework.Legacy.Core.Awaiter.IAwaiter<T> GetAwaiter();
    }
}
