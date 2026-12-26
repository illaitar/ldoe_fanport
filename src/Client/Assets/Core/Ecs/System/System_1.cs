// PORTED_CLASS: Assets.Core.Ecs.System.System`1
using System.Collections.Generic;
using Assets.Core.Models.Identified;

namespace Assets.Core.Ecs.System
{
    public abstract class System<T> : ISystem, IIdentified
    {
        protected readonly List<T> _items = new List<T>();
        protected readonly List<T> _removed = new List<T>();
        protected readonly HashSet<T> _removedHash = new HashSet<T>();
        private readonly int _chunkCount;
        private readonly double[] _chunksElapsedTime;
        private int _currentChunk;
        private bool _paused;

        // PORTED_RVA: 0x7b9d0e0
        public string Id { get; }

        // PORTED_RVA: 0x7b9d0e8
        public IReadOnlyList<T> Items => _items;

        // PORTED_RVA: 0x7b9d0f0
        protected System(string id, int chunkCount = 1)
        {
            Id = id;
            _chunkCount = (chunkCount < 1) ? 1 : chunkCount;
            _chunksElapsedTime = new double[_chunkCount];
        }

        // PORTED_RVA: 0x7b9d254
        public void Add(T item)
        {
            _items.Add(item);
            OnItemAdded(item);
        }

        // PORTED_RVA: 0x7b9d2f0
        protected virtual void OnItemAdded(T item)
        {
        }

        // PORTED_RVA: 0x7b9d2f4
        public void Remove(T item)
        {
            _removed.Add(item);
            _removedHash.Add(item);
        }

        // PORTED_RVA: 0x7b9d39c
        public void Pause(bool pause)
        {
            _paused = pause;
        }

        // PORTED_RVA: 0x7b9d3a4
        public virtual void Update(double deltaTime)
        {
            if (!_paused)
            {
                RemoveItems();
                UpdateCurrentItems(deltaTime);
            }
        }

        // PORTED_RVA: 0x7b9d3fc
        private void UpdateCurrentItems(double deltaTime)
        {
            for (int i = 0; i < _chunkCount; i++)
            {
                _chunksElapsedTime[i] += deltaTime;
            }
            double deltaTime2 = _chunksElapsedTime[_currentChunk];
            _chunksElapsedTime[_currentChunk] = 0.0;
            int count = _items.Count;
            int num = count * _currentChunk / _chunkCount;
            int num2 = count * (_currentChunk + 1) / _chunkCount;
            _currentChunk = (_currentChunk + 1) % _chunkCount;
            for (int j = num; j < num2 && j < _items.Count; j++)
            {
                T val = _items[j];
                if (!_removedHash.Contains(val))
                {
                    Update(val, deltaTime2);
                }
            }
        }

        // PORTED_RVA: 0x7b9d538
        private void RemoveItems()
        {
            for (int i = 0; i < _removed.Count; i++)
            {
                T val = _removed[i];
                _items.Remove(val);
                OnItemRemoved(val);
            }
            _removedHash.Clear();
            _removed.Clear();
        }

        // PORTED_RVA: 0x7b9d618
        protected virtual void OnItemRemoved(T item)
        {
        }

        protected abstract void Update(T item, double deltaTime);

        // PORTED_RVA: 0x7b9d61c
        public void Clear()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                Remove(_items[i]);
            }
        }
    }
}
