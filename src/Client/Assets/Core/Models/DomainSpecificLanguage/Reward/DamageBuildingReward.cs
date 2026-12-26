// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DamageBuildingReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DamageBuildingReward : Reward
    {
        private readonly IAmount _damage;

        // PORTED_RVA: 0x46e3154
        public DamageBuildingReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _damage = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("damage", 0));
        }

        // PORTED_RVA: 0x46e32c0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)arguments.GetObject("location");
            int amount = (int)_damage.Generate(entity.Context.Player);
            ((IBuilding)entity).DamageBuilding(entity.Context.Player, location, amount);
            return EmptyRewardResult.Instance;
        }
    }
}
