// PORTED_CLASS: Models.Prices.RequirementPrice
using Framework.Legacy.Core.DescriptionReader;
using Models.Requirements;
using Models.Rewards;

namespace Models.Prices
{
    public class RequirementPrice : SyncPriceDescription
    {
        private readonly ISyncRequirement _requirement;
        private readonly ISyncPrice _truePrice;
        private readonly ISyncPrice _falsePrice;

        // PORTED_RVA: 0x8b0adbc
        public RequirementPrice(IDescriptionReader reader)
            : base(reader)
        {
            _requirement = reader.TryGetNode("requirement").Build<ISyncRequirement>();
            _truePrice = reader.TryGetNode("true_price").Build<ISyncPrice>();
            _falsePrice = reader.TryGetNode("false_price").Build<ISyncPrice>();
        }

        // PORTED_RVA: 0x8b0b148
        public override bool Check(IEntityContext context)
        {
            return _requirement.Check(context) ? _truePrice.Check(context) : _falsePrice.Check(context);
        }

        // PORTED_RVA: 0x8b0b278
        public override void Pay(IEntityContext context)
        {
            if (_requirement.Check(context))
            {
                _truePrice.Pay(context);
            }
            else
            {
                _falsePrice.Pay(context);
            }
        }
    }
}
