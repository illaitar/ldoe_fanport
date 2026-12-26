// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.KittenGrowthBoostReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class KittenGrowthBoostReward : Reward
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x46fb6e4
        public KittenGrowthBoostReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x46fb814
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            double boost = _amount.Generate(entity, arguments);
            CatsModel catsModel = entity.Context.Player.CatsModel;
            foreach ((int _, CatInventoryStackBase cat) in catsModel.GetCats())
            {
                if (cat is KittenInventoryStack kitten)
                {
                    catsModel.ChangeKittenTimer(kitten, kitten.EndTs - boost);
                }
            }
            return EmptyRewardResult.Instance;
        }
    }
}
