// PORTED_CLASS: UnityEngine.UI.Extensions.SetPropertyUtility

namespace UnityEngine.UI.Extensions
{
    internal static class SetPropertyUtility
    {
        // PORTED_RVA: 0x957fe30
        public static bool SetColor(ref Color currentValue, Color newValue)
        {
            if (currentValue.r == newValue.r && currentValue.g == newValue.g && currentValue.b == newValue.b && currentValue.a == newValue.a)
            {
                return false;
            }
            currentValue = newValue;
            return true;
        }

        // PORTED_RVA: 0x684de5c
        public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
        {
            if (currentValue.Equals(newValue))
            {
                return false;
            }
            currentValue = newValue;
            return true;
        }

        // PORTED_RVA: 0x684de00
        public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
        {
            if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
            {
                return false;
            }
            currentValue = newValue;
            return true;
        }
    }
}
