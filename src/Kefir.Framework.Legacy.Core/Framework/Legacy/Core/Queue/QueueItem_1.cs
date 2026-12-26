// PORTED_CLASS: Framework.Legacy.Core.Queue.QueueItem`1
namespace Framework.Legacy.Core.Queue
{
    internal class QueueItem<T> where T : class
    {
        private readonly T _item;
        public QueueItem<T> Next;

        public T Item
        {
            // PORTED_RVA: 0x77e5018
            get => _item;
        }

        // PORTED_RVA: 0x77e4fe8
        public QueueItem(T item)
        {
            _item = item;
        }
    }
}
