// PORTED_CLASS: Extensions.ArrayResultValue
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Extensions
{
    public class ArrayResultValue : IList<object>, ICollection<object>, IEnumerable<object>, IEnumerable, ICustomValue
    {
        private object[] _data;

        // PORTED_RVA: 0x60af05c
        public int Count => _data.Length;

        // PORTED_RVA: 0x60af074
        public bool IsReadOnly { get; }

        // PORTED_RVA: 0x60af1fc
        // PORTED_RVA: 0x60af22c
        public object this[int index]
        {
            get => _data[index];
            set => _data[index] = value;
        }

        // PORTED_RVA: 0x60ae658
        public ArrayResultValue()
        {
        }

        // PORTED_RVA: 0x60ae660
        public void Deserialize(CollectionsValue collectionsValue, BinaryReader stream)
        {
            int count = stream.ReadInt32();
            _data = new object[count];
            for (int i = 0; i < count; i++)
            {
                _data[i] = GetValue(collectionsValue, stream);
            }
        }

        // PORTED_RVA: 0x60ae780
        private ICustomValue GetValue(CollectionsValue collectionsValue, BinaryReader stream)
        {
            byte type = stream.ReadByte();
            switch (type)
            {
                case 0:
                    DictResultValue dict = new DictResultValue();
                    dict.Deserialize(collectionsValue, stream);
                    return dict;
                case 1:
                    ArrayResultValue array = new ArrayResultValue();
                    array.Deserialize(collectionsValue, stream);
                    return array;
                case 2:
                    return GetProxyObject(collectionsValue, stream);
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x60aeb68
        private static ICustomValue GetProxyObject(CollectionsValue collectionsValue, BinaryReader stream)
        {
            byte id = stream.ReadByte();
            int index = stream.ReadInt32();
            switch (id)
            {
                case 0:
                    return collectionsValue.IntCollectionValue.GetCustomValue(index);
                case 1:
                    return collectionsValue.LongCollectionValue.GetCustomValue(index);
                case 2:
                    return collectionsValue.FloatCollectionValue.GetCustomValue(index);
                case 3:
                    return collectionsValue.DoubleCollectionValue.GetCustomValue(index);
                case 4:
                    return collectionsValue.BoolCollectionValue.GetCustomValue(index);
                case 5:
                    return collectionsValue.StringCollectionValue.GetCustomValue(index);
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x60a2fb4
        public IEnumerator<object> GetEnumerator()
        {
            foreach (object item in _data)
            {
                yield return item;
            }
        }

        // PORTED_RVA: 0x60aed50
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x60aed54
        public void Add(object item)
        {
            _data = _data.Concat(new object[] { item }).ToArray();
        }

        // PORTED_RVA: 0x60aee50
        public void Clear()
        {
            _data = new object[0];
        }

        // PORTED_RVA: 0x60aeea8
        public bool Contains(object item)
        {
            return _data.Contains(item);
        }

        // PORTED_RVA: 0x60aef00
        public void CopyTo(object[] array, int arrayIndex)
        {
            Array.Copy(_data, 0, array, arrayIndex, _data.Length);
        }

        // PORTED_RVA: 0x60aef28
        public bool Remove(object item)
        {
            bool contains = Contains(item);
            if (contains)
            {
                _data = _data.Where(x => x != item).ToArray();
            }
            return contains;
        }

        // PORTED_RVA: 0x60af07c
        public int IndexOf(object item)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x60af0b4
        public void Insert(int index, object item)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x60af0ec
        public void RemoveAt(int indexToRemove)
        {
            _data = _data.Where((_, index) => index != indexToRemove).ToArray();
        }

        // PORTED_RVA: 0x60af294
        public object GetInsideData()
        {
            object[] result = new object[_data.Length];
            for (int i = 0; i < _data.Length; i++)
            {
                result[i] = _data[i].NormalizeToPrimitiveValue();
            }
            return result;
        }

        // PORTED_RVA: 0x60af448
        public int GetHash()
        {
            return _data.GetHashCode();
        }
    }
}
