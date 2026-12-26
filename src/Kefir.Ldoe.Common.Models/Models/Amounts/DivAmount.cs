// PORTED_CLASS: Models.Amounts.DivAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class DivAmount : SyncAmount
    {
        private readonly ISyncAmount _first;
        private readonly ISyncAmount _second;

        // PORTED_RVA: 0x8b06cd8
        public DivAmount(IDescriptionReader reader)
            : base(reader)
        {
            _first = reader.GetNode("first").Build<ISyncAmount>();
            _second = reader.GetNode("second").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8b07108
        public override float Get(IEntityContext context)
        {
            return _first.Get(context) / _second.Get(context);
        }
    }
}
