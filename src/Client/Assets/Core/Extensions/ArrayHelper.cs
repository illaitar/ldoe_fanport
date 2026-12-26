// PORTED_CLASS: Assets.Core.Extensions.ArrayHelper
namespace Assets.Core.Extensions
{
    public class ArrayHelper
    {
        // PORTED_RVA: 0x64e90c8
        public static void ResizeIfNeeded<T>(ref T[] array, int minCapacity)
        {
            if (array.Length < minCapacity)
            {
                int newSize = array.Length * 2;
                if (newSize <= minCapacity)
                {
                    newSize = minCapacity;
                }
                global::System.Array.Resize(ref array, newSize);
            }
        }

        // PORTED_RVA: 0x5b58904
        public ArrayHelper()
        {
        }
    }
}
