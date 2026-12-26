// PORTED_CLASS: Framework.Legacy.Core.PropertyMask.PropertyMask
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Property;

namespace Framework.Legacy.Core.PropertyMask
{
    public class PropertyMask : IPropertyMask, IEnumerable<IProperty>, IEnumerable
    {
        private readonly IList<ulong> _masks = new List<ulong>();
        private readonly IDictionary<string, int> _indexesCache = new Dictionary<string, int>();
        private readonly IDictionary<int, IProperty> _propertyCache = new Dictionary<int, IProperty>();
        private int _size;

        // PORTED_RVA: 0x88e47f4
        public PropertyMask()
        {
        }

        // PORTED_RVA: 0x88e4924
        public PropertyMask(int size)
        {
            UpdateSize(size);
        }

        // PORTED_RVA: 0x88e4bc8
        public void AddProperty(IProperty property, int index)
        {
            if (index < 0)
            {
                throw new ArgumentException("index < 0");
            }

            _indexesCache.Add(property.Id, index);
            _propertyCache.Add(index, property);
            UpdateSize(index + 1);
        }

        // PORTED_RVA: 0x88e4a64
        private void UpdateSize(int size)
        {
            while (_masks.Count * 64 < size)
            {
                _masks.Add(0UL);
            }

            _size = Math.Max(size, _size);
        }

        // PORTED_RVA: 0x88e4dd0
        public void Set(IProperty property)
        {
            int index = _indexesCache[property.Id];
            int maskIndex = index / 64;
            _masks[maskIndex] |= GetMask(index);
        }

        // PORTED_RVA: 0x88e5004
        public void Clear()
        {
            for (int i = 0; i < _masks.Count; i++)
            {
                _masks[i] = 0UL;
            }
        }

        // PORTED_RVA: 0x88e5148
        public void Read(IBinaryReadStream stream)
        {
            int count = _masks.Count;
            if (count <= 0)
            {
                return;
            }

            int lastIndex = count - 1;
            for (int i = 0; i < lastIndex; i++)
            {
                stream.TryReadBits(out ulong bits, 64);
                _masks[i] = bits;
            }

            stream.TryReadBits(out ulong lastBits, (byte)(_size - lastIndex * 64));
            _masks[lastIndex] = lastBits;
        }

        // PORTED_RVA: 0x88e5400
        // PORTED_RVA: 0x88e546c
        // PORTED_RVA: 0x88e554c
        // PORTED_RVA: 0x88e5568
        // PORTED_RVA: 0x88e58c4
        // PORTED_RVA: 0x88e5974
        // PORTED_RVA: 0x88e597c
        // PORTED_RVA: 0x88e59b4
        public IEnumerator<IProperty> GetEnumerator()
        {
            foreach (int index in GetIndexes())
            {
                if (_propertyCache.TryGetValue(index, out IProperty property))
                {
                    yield return property;
                }
            }
        }

        // PORTED_RVA: 0x88e5494
        // PORTED_RVA: 0x88e5514
        // PORTED_RVA: 0x88e59bc
        // PORTED_RVA: 0x88e59c0
        // PORTED_RVA: 0x88e5ba0
        // PORTED_RVA: 0x88e5ba8
        // PORTED_RVA: 0x88e5be0
        // PORTED_RVA: 0x88e5c08
        // PORTED_RVA: 0x88e5cac
        public IEnumerable<int> GetIndexes()
        {
            for (int i = 0; i < _masks.Count; i++)
            {
                ulong mask = _masks[i];
                for (int bit = 0; bit < 64; bit++)
                {
                    int index = (i << 6) + bit;
                    if (index >= _size)
                    {
                        break;
                    }

                    if (((mask >> bit) & 1UL) != 0UL)
                    {
                        yield return index;
                    }
                }
            }
        }

        // PORTED_RVA: 0x88e5548
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x88e4ff8
        private ulong GetMask(int index)
        {
            return 1UL << index;
        }
    }
}
