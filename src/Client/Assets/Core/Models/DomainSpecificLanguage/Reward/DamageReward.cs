// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DamageReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DamageReward : Reward
    {
        private readonly HitSource _hitSource;

        // PORTED_RVA: 0x46e365c
        public IAmount Amount { get; }

        // PORTED_RVA: 0x46e3664
        public DamageReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
            _hitSource = (HitSource)descrNode.GetInt("hit_source");
        }

        // PORTED_RVA: 0x46e37fc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            EmptyRewardResult result = new EmptyRewardResult(Type);
            CharacterModel character = (CharacterModel)entity;
            if (!character.IsDead)
            {
                character.StraightHit((int)Amount.Generate(character, arguments), _hitSource);
            }
            return result;
        }
    }
}
