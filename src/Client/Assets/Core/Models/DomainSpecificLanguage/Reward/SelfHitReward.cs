// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SelfHitReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SelfHitReward : Reward
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x4721a34
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x4721a3c
        public SelfHitReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetValue<object>("amount"));
        }

        // PORTED_RVA: 0x4721b64
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            if (!character.IsDead)
            {
                int damage = (int)_amount.Generate(character);
                character.StraightHit(damage, HitSource.None);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
