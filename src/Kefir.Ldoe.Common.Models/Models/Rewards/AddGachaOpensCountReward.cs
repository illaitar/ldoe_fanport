// PORTED_CLASS: Models.Rewards.AddGachaOpensCountReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Models.Amounts;
using Models.Model.Gacha;
using Models.RewardResult;

namespace Models.Rewards
{
    public class AddGachaOpensCountReward : SyncReward
    {
        private readonly string _gachaId;
        private readonly ISyncAmount _addAmount;

        // PORTED_RVA: 0x8ad794c
        public AddGachaOpensCountReward(IDescriptionReader reader)
            : base(reader)
        {
            _gachaId = reader.GetNode("gacha").AsString();
            _addAmount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8aec8b0
        public override IRewardResult Award(IEntityContext context)
        {
            if (!context.Entity.Get<ICollectionModel<IGacha>>("gachas").TryGetValue(_gachaId, out IGacha gacha))
            {
                return EmptyRewardResult.Unsuccessful;
            }
            gacha.SetOpensCount(gacha.OpensCount + _addAmount.Get(context));
            return EmptyRewardResult.Successul;
        }
    }
}
