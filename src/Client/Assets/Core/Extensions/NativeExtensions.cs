// PORTED_CLASS: Assets.Core.Extensions.NativeExtensions
namespace Assets.Core.Extensions
{
    public static class NativeExtensions
    {
        public static class JavaObjectConverter
        {
            // PORTED_RVA: 0x693692c
            public static global::System.Collections.Generic.IEnumerable<T> ConvertList<T>(global::UnityEngine.AndroidJavaObject listJavaObject, global::System.Func<global::UnityEngine.AndroidJavaObject, T> convertItem)
            {
                int size = listJavaObject.Call<int>("size", global::System.Array.Empty<object>());
                T[] result = new T[size];
                for (int i = 0; i < size; i++)
                {
                    using (global::UnityEngine.AndroidJavaObject item = listJavaObject.Call<global::UnityEngine.AndroidJavaObject>("get", i))
                    {
                        result[i] = convertItem(item);
                    }
                }
                return result;
            }

            // PORTED_RVA: 0x6936dac
            public static global::System.Collections.Generic.IEnumerable<T> ConvertPrimitivesList<T>(global::UnityEngine.AndroidJavaObject listJavaObject)
            {
                int size = listJavaObject.Call<int>("size", global::System.Array.Empty<object>());
                T[] result = new T[size];
                for (int i = 0; i < size; i++)
                {
                    result[i] = listJavaObject.Call<T>("get", i);
                }
                return result;
            }

            // PORTED_RVA: 0x69370e8
            public static global::UnityEngine.AndroidJavaObject ToArrayList<T>(global::System.Collections.Generic.IEnumerable<T> itemsToAdd)
            {
                global::UnityEngine.AndroidJavaObject arrayList = new global::UnityEngine.AndroidJavaObject("java.util.ArrayList", global::System.Array.Empty<object>());
                foreach (T item in itemsToAdd)
                {
                    arrayList.Call<bool>("add", item);
                }
                return arrayList;
            }
        }
    }
}
