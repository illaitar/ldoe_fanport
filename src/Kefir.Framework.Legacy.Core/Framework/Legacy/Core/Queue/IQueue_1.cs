// PORTED_CLASS: Framework.Legacy.Core.Queue.IQueue`1
namespace Framework.Legacy.Core.Queue
{
    public interface IQueue<T> where T : class
    {
        void Enqueue(T item);
        bool Dequeue(out T item);
    }
}
