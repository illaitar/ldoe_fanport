// PORTED_CLASS: BzKovSoft.ObjectSlicer.LinkedLoop`1
using System;
using System.Collections.Generic;

namespace BzKovSoft.ObjectSlicer
{
    public class LinkedLoop<T>
    {
        public int size;
        public LoopNode<T> first;
        public LoopNode<T> last;

        // PORTED_RVA: 0x6f370d4
        public LinkedLoop()
        {
        }

        // PORTED_RVA: 0x6f370dc
        public LinkedLoop(List<T> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                AddLast(new LoopNode<T>(this, list[i]));
            }
        }

        // PORTED_RVA: 0x6f371a8
        public void InsertAfter(LoopNode<T> position, LoopNode<T> nodeFrom, LoopNode<T> nodeTo)
        {
            int num = 1;
            LoopNode<T> loopNode = nodeFrom;
            while (loopNode != nodeTo)
            {
                if (num > loopNode.list.size)
                {
                    throw new InvalidOperationException();
                }
                loopNode = loopNode.next;
                num++;
            }
            size += num;
            LinkedLoop<T> list = nodeFrom.list;
            list.size -= num;
            if (list.size != 0)
            {
                throw new InvalidOperationException("Not full utilization is not supportet now.");
            }
            list.first = null;
            list.last = null;
            if (last == position)
            {
                last = nodeTo;
            }
            LoopNode<T> next = position.next;
            position.next = nodeFrom;
            next.previous = nodeTo;
            nodeFrom.previous = position;
            nodeTo.next = next;
            LoopNode<T> loopNode2 = nodeFrom;
            while (true)
            {
                loopNode2.list = this;
                if (loopNode2 == nodeTo)
                {
                    break;
                }
                loopNode2 = loopNode2.next;
            }
        }

        // PORTED_RVA: 0x6f37348
        public void AddLast(LoopNode<T> node)
        {
            size++;
            if (first == null)
            {
                first = node;
            }
            if (last == null)
            {
                last = node;
            }
            node.previous = last;
            node.next = first;
            first.previous = node;
            last.next = node;
            last = node;
        }

        // PORTED_RVA: 0x6f37400
        public void AddFirst(T value)
        {
            size++;
            LoopNode<T> loopNode = new LoopNode<T>(this, value);
            if (first == null)
            {
                first = loopNode;
            }
            if (last == null)
            {
                last = loopNode;
            }
            loopNode.previous = last;
            loopNode.next = first;
            first.previous = loopNode;
            last.next = loopNode;
            first = loopNode;
        }

        // PORTED_RVA: 0x6f374f8
        public void InsertAfter(LoopNode<T> node, T value)
        {
            size++;
            LoopNode<T> loopNode = new LoopNode<T>(this, value);
            if (last == node)
            {
                last = loopNode;
            }
            loopNode.previous = node;
            loopNode.next = node.next;
            node.next.previous = loopNode;
            node.next = loopNode;
        }

        // PORTED_RVA: 0x6f375d4
        public void AddLast(T value)
        {
            AddLast(new LoopNode<T>(this, value));
        }

        // PORTED_RVA: 0x6f37644
        public override string ToString()
        {
            return "Size: " + size;
        }
    }
}
