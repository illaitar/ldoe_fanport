// PORTED_CLASS: Models.Amounts.ModAmount
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Amounts
{
    public class ModAmount : SyncAmount
    {
        private readonly ISyncAmount _first;
        private readonly ISyncAmount _second;

        // PORTED_RVA: 0x8b0797c
        public ModAmount(IDescriptionReader reader)
            : base(reader)
        {
            _first = reader.GetNode("first").Build<ISyncAmount>();
            _second = reader.GetNode("second").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8b07bf4
        public override float Get(IEntityContext context)
        {
            return (int)_first.Get(context) % (int)_second.Get(context);
        }
    }
}
