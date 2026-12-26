// PORTED_CLASS: Framework.Legacy.Core.Queue.LockFreeQueue`1
using System.Threading;

namespace Framework.Legacy.Core.Queue
{
    public class LockFreeQueue<T> : IQueue<T> where T : class
    {
        private QueueItem<T> _head;
        private QueueItem<T> _tail;

        // PORTED_RVA: 0x745aaac
        public LockFreeQueue()
        {
            QueueItem<T> node = new QueueItem<T>(null);
            _head = node;
            _tail = node;
        }

        // PORTED_RVA: 0x745ab24
        public void Enqueue(T item)
        {
            QueueItem<T> node = new QueueItem<T>(item);
            while (true)
            {
                QueueItem<T> tail = _tail;
                QueueItem<T> next = tail.Next;
                if (next == null)
                {
                    if (CompareAndSwap(ref tail.Next, null, node))
                    {
                        CompareAndSwap(ref _tail, tail, node);
                        return;
                    }
                }
                else
                {
                    CompareAndSwap(ref _tail, tail, next);
                }
            }
        }

        // PORTED_RVA: 0x745ac00
        public bool Dequeue(out T item)
        {
            item = null;
            while (true)
            {
                QueueItem<T> head = _head;
                QueueItem<T> tail = _tail;
                QueueItem<T> next = head.Next;
                if (head == tail)
                {
                    if (next == null)
                    {
                        return false;
                    }

                    CompareAndSwap(ref _tail, tail, next);
                }
                else
                {
                    item = next.Item;
                    if (CompareAndSwap(ref _head, head, next))
                    {
                        return true;
                    }
                }
            }
        }

        // PORTED_RVA: 0x62b37ec
        private bool CompareAndSwap<TItem>(ref TItem location, TItem comparand, TItem newValue) where TItem : class
        {
            return Interlocked.CompareExchange(ref location, newValue, comparand) == comparand;
        }
    }
}
