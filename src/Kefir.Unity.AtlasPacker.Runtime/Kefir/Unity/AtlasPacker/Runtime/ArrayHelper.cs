// PORTED_CLASS: Kefir.Unity.AtlasPacker.Runtime.ArrayHelper
using System;

namespace Kefir.Unity.AtlasPacker.Runtime
{
    public static class ArrayHelper
    {
        // PORTED_RVA: 0x64e91a4
        public static void EnsureCapacity<T>(ref T[] array, int capacity)
        {
            if (array == null)
            {
                int size = capacity - 1;
                size |= size >> 1;
                size |= size >> 2;
                size |= size >> 4;
                size |= size >> 8;
                size |= size >> 16;
                size++;
                array = new T[size <= 8 ? 8 : size];
            }
            else if (array.Length < capacity)
            {
                int size = capacity - 1;
                size |= size >> 1;
                size |= size >> 2;
                size |= size >> 4;
                size |= size >> 8;
                size |= size >> 16;
                size++;
                Array.Resize(ref array, size);
            }
        }
    }
}
