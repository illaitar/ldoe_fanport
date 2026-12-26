// PORTED_CLASS: Models.Extensions.EmptyRaw
using Framework.Legacy.Core.Value;

namespace Models.Extensions
{
    public class EmptyRaw : EmptyRawBase<string, object>
    {
        private static readonly EmptyRaw Default;

        // PORTED_RVA: 0x8c13f08
        public static EmptyRaw<IValue> DefaultIValue { get; }

        // PORTED_RVA: 0x8c13fa8
        static EmptyRaw()
        {
            Default = new EmptyRaw();
            DefaultIValue = new EmptyRaw<IValue>();
        }

        // PORTED_RVA: 0x8c13f60
        public EmptyRaw()
        {
        }
    }
}
