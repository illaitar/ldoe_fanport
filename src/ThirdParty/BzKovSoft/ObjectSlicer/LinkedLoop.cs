// PORTED_CLASS: BzKovSoft.ObjectSlicer.LinkedLoop
namespace BzKovSoft.ObjectSlicer
{
    public static class LinkedLoop
    {
        // PORTED_RVA: 0x672be8c
        public static LinkedLoop<T> ConcatList<T>(LinkedLoop<T> listA, LinkedLoop<T> listB)
        {
            if (listA.size == 0)
            {
                return listB;
            }
            if (listB.size == 0)
            {
                return listA;
            }
            LinkedLoop<T> linkedLoop = new LinkedLoop<T>();
            linkedLoop.size = listA.size + listB.size;
            linkedLoop.first = listA.first;
            linkedLoop.last = listB.last;
            linkedLoop.first.previous = linkedLoop.last;
            linkedLoop.last.next = linkedLoop.first;
            listA.last.next = listB.first;
            listB.first.previous = listA.last;
            LoopNode<T> loopNode = linkedLoop.first;
            do
            {
                loopNode.list = linkedLoop;
                loopNode = loopNode.next;
            }
            while (loopNode != linkedLoop.first);
            listA.first = null;
            listA.last = null;
            listA.size = 0;
            listB.first = null;
            listB.last = null;
            listB.size = 0;
            return linkedLoop;
        }
    }
}
