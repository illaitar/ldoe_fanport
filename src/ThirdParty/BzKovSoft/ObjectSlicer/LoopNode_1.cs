// PORTED_CLASS: BzKovSoft.ObjectSlicer.LoopNode`1
namespace BzKovSoft.ObjectSlicer
{
    public class LoopNode<T>
    {
        public LinkedLoop<T> list;
        public T value;
        public LoopNode<T> previous;
        public LoopNode<T> next;

        // PORTED_RVA: 0x745f34c
        public LoopNode(LinkedLoop<T> list, T value)
        {
            this.list = list;
            this.value = value;
        }

        // PORTED_RVA: 0x745f388
        public void Remove()
        {
            list.size--;
            if (list.size == 0)
            {
                list.first = null;
                list.last = null;
                list = null;
                next = null;
                previous = null;
                return;
            }
            if (list.first == this)
            {
                list.first = next;
            }
            if (list.last == this)
            {
                list.last = previous;
            }
            next.previous = previous;
            previous.next = next;
        }

        // PORTED_RVA: 0x745f474
        public override string ToString()
        {
            return "Node: " + value.ToString();
        }
    }
}
