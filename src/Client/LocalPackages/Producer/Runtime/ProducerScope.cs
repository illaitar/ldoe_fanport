// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerScope
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace LocalPackages.Producer.Runtime
{
    public sealed class ProducerScope
    {
        private readonly List<ProducerScope> _children = new List<ProducerScope>();
        private Action _ended;

        // PORTED_RVA: 0x5f0c914
        // PORTED_RVA: 0x5f0c87c
        public event Action Ended
        {
            add
            {
                if (!IsAlive)
                    return;
                _ended += value;
            }
            remove => _ended -= value;
        }

        // PORTED_RVA: 0x5f0ce8c
        public object Owner { get; }

        // PORTED_RVA: 0x5f0ce94
        // PORTED_RVA: 0x5f0ce9c
        public ProducerScope Parent { get; private set; }

        // PORTED_RVA: 0x5f0cea4
        public IReadOnlyList<ProducerScope> Children => _children;

        // PORTED_RVA: 0x5f0ceac
        // PORTED_RVA: 0x5f0ceb4
        public bool IsAlive { get; private set; } = true;

        // PORTED_RVA: 0x5f0cdcc
        private ProducerScope(object owner, ProducerScope parent)
        {
            Owner = owner;
            Parent = parent;
        }

        // PORTED_RVA: 0x5f0cebc
        public static ProducerScope CreateRoot(object owner = null)
        {
            return new ProducerScope(owner, null);
        }

        // PORTED_RVA: 0x5f0cf18
        public ProducerScope CreateChild(object owner = null)
        {
            if (!IsAlive)
                return null;

            ProducerScope child = new ProducerScope(owner, this);
            _children.Add(child);
            return child;
        }

        // PORTED_RVA: 0x5f0d004
        public void End()
        {
            if (!IsAlive)
                return;

            IsAlive = false;
            while (_children.Count > 0)
            {
                int lastIndex = _children.Count - 1;
                ProducerScope child = _children[lastIndex];
                _children.RemoveAt(lastIndex);
                child.End();
            }

            if (Parent != null)
                Parent._children.Remove(this);

            Parent = null;
            Action ended = _ended;
            _ended = null;
            if (ended == null)
                return;

            Delegate[] list = ended.GetInvocationList();
            for (int i = 0; i < list.Length; i++)
                ((Action)list[i])();
        }

        // PORTED_RVA: 0x5f0d24c
        public override string ToString()
        {
            return Owner == null ? "root" : Owner.GetType().ToString();
        }
    }
}
