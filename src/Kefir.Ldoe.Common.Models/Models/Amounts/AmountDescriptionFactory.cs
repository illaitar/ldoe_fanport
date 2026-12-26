// PORTED_CLASS: Models.Amounts.AmountDescriptionFactory
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Factory;

namespace Models.Amounts
{
    public class AmountDescriptionFactory : RegisterFactory<ISyncAmount, IDescriptionReader>, ITypedDescriptionFactory<ISyncAmount>, IRegisterFactory<ISyncAmount, IDescriptionReader>, IFactory<ISyncAmount, IDescriptionReader>
    {
        // PORTED_RVA: 0x8b06ab4
        protected override string GetType(IDescriptionReader reader)
        {
            if (reader.AsFloat(float.MinValue) != float.MinValue)
            {
                return "primitive";
            }
            return reader.TryGetNode("type").AsString("");
        }

        // PORTED_RVA: 0x8b06c90
        public AmountDescriptionFactory()
        {
        }
    }
}
