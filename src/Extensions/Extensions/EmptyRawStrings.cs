// PORTED_CLASS: Extensions.EmptyRawStrings
namespace Extensions
{
    public class EmptyRawStrings : EmptyRawBase<string, string>
    {
        // PORTED_RVA: 0x609a1e8
        public static EmptyRawStrings Default = new EmptyRawStrings();

        // PORTED_RVA: 0x609a1a0
        public EmptyRawStrings()
        {
        }
    }
}
