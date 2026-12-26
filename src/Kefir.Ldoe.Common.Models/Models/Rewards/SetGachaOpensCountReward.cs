// PORTED_CLASS: Models.Rewards.SetGachaOpensCountReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Models.Amounts;
using Models.Model.Gacha;
using Models.RewardResult;

namespace Models.Rewards
{
    public class SetGachaOpensCountReward : SyncReward
    {
        private readonly string _gachaId;
        private readonly ISyncAmount _amount;

        // PORTED_RVA: 0x8ad7c00
        public SetGachaOpensCountReward(IDescriptionReader reader)
            : base(reader)
        {
            _gachaId = reader.GetNode("gacha").AsString();
            _amount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8af12bc
        public override IRewardResult Award(IEntityContext context)
        {
            if (!context.Entity.Get<ICollectionModel<IGacha>>("gachas").TryGetValue(_gachaId, out IGacha gacha))
            {
                return EmptyRewardResult.Unsuccessful;
            }
            gacha.SetOpensCount(_amount.Get(context));
            return EmptyRewardResult.Successul;
        }
    }
}
