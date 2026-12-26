// PORTED_CLASS: Models.Amounts.SyncAmount
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Models.Rewards;

namespace Models.Amounts
{
    public abstract class SyncAmount : Typed, ISyncAmount, ITyped, IIdentified
    {
        // PORTED_RVA: 0x8b06f50
        protected SyncAmount(IDescriptionReader reader)
            : base(reader.Id, reader.TryGetNode("type").AsString(""))
        {
        }

        // PORTED_RVA: 0x8b083f8
        protected SyncAmount()
            : base(string.Empty, string.Empty)
        {
        }

        public abstract float Get(IEntityContext context);
    }
}
