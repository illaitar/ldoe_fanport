// PORTED_CLASS: Models.Converter.ConverterDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;

namespace Models.Converter
{
    public abstract class ConverterDescription : Typed, IConverterDescription, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8c47b80
        protected ConverterDescription(IDescriptionReader reader)
            : base(reader.Id, reader.TryGetNode("type").AsString(""))
        {
        }

        public abstract long Convert(long amount);
    }
}
