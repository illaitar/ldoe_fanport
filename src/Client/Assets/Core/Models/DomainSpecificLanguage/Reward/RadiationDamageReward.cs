// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RadiationDamageReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RadiationDamageReward : Reward
    {
        private readonly IAmount _decrease;

        // PORTED_RVA: 0x470d04c
        public RadiationDamageReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _decrease = BuildDescription<IAmount>(descrNode.GetValue("decrease", 0));
        }

        // PORTED_RVA: 0x470d17c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            LimitedResource health = character.Stats.Get<LimitedResource>("health");
            double decrease = _decrease.Generate(character, arguments);
            double remaining = health.Maximum - (decrease + health.DecreaseAmount);
            double current = health.GetAmount();
            if (remaining < current)
            {
                character.StraightHit((int)(current - remaining), HitSource.Radiation);
            }

            health.DecreaseAmount = decrease + health.DecreaseAmount;
            return new StaticResourceRewardResult(Type, "health", decrease);
        }
    }
}
