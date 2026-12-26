// PORTED_CLASS: Models.Amounts.MultAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class MultAmount : SyncAmount
    {
        private readonly ISyncAmount _first;
        private readonly ISyncAmount _second;

        // PORTED_RVA: 0x8b07d48
        public MultAmount(IDescriptionReader reader)
            : base(reader)
        {
            _first = reader.GetNode("first").Build<ISyncAmount>();
            _second = reader.GetNode("second").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8b07fc0
        public override float Get(IEntityContext context)
        {
            return _first.Get(context) * _second.Get(context);
        }
    }
}
