// PORTED_CLASS: Assets.Core.Extensions.SerializeWriterExtension
namespace Assets.Core.Extensions
{
    public static class SerializeWriterExtension
    {
        // PORTED_RVA: 0x684bae0
        public static void TryWriteNotDefaultValue<T>(this global::Assets.Core.Any.ISerializeWriter writer, string key, T value, ref bool hasAny)
        {
            if (!global::System.Collections.Generic.EqualityComparer<T>.Default.Equals(value, default(T)))
            {
                if (value is string str && string.IsNullOrEmpty(str))
                {
                    return;
                }
                if (hasAny)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(key, value);
                hasAny = true;
            }
        }

        // PORTED_RVA: 0x5b603fc
        public static void TryWriteNotDefaultValue(this global::Assets.Core.Any.ISerializeWriter writer, string key, object value, bool isDefault, ref bool hasAny)
        {
            if (!isDefault)
            {
                if (hasAny)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(key, value);
                hasAny = true;
            }
        }
    }
}
