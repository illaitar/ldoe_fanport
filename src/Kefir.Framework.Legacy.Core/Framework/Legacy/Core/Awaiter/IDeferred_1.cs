// PORTED_CLASS: Framework.Legacy.Core.Awaiter.IDeferred`1
namespace Framework.Legacy.Core.Awaiter
{
    public interface IDeferred<T> : global::Framework.Legacy.Core.Awaiter.IAwaiter<T>, global::System.Runtime.CompilerServices.INotifyCompletion
    {
        void Complete(T result);
        void CompleteWithException(global::System.Exception ex);
    }
}
