// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HordeAttackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HordeAttackReward : Reward
    {
        private readonly string _horde;

        // PORTED_RVA: 0x46f4fc8
        public HordeAttackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _horde = descrNode.GetString("horde", string.Empty);
        }

        // PORTED_RVA: 0x46f5054
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IPlayerBuilderModel>("builder").HordeAttack(_horde);
            return new EmptyRewardResult(Type);
        }
    }
}
