// PORTED_CLASS: Extensions.EmptyRaw
namespace Extensions
{
    public class EmptyRaw : EmptyRawBase<string, object>
    {
        // PORTED_RVA: 0x6099fec
        // PORTED_RVA: 0x609a0e4
        public static EmptyRaw Default { get; } = new EmptyRaw();

        // PORTED_RVA: 0x609a044
        public static EmptyRawBase<string, string> DefaultString { get; } = new EmptyRawBase<string, string>();

        // PORTED_RVA: 0x609a09c
        public EmptyRaw()
        {
        }
    }
}
