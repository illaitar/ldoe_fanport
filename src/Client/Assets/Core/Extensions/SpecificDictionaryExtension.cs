// PORTED_CLASS: Assets.Core.Extensions.SpecificDictionaryExtension
namespace Assets.Core.Extensions
{
    public static class SpecificDictionaryExtension
    {
        // PORTED_RVA: 0x685c2e4
        public static bool TryAdd<T>(this global::System.Collections.Generic.IDictionary<int, T> dict, int id, T value)
        {
            if (dict.ContainsKey(id))
            {
                return false;
            }
            dict.Add(id, value);
            return true;
        }
    }
}
