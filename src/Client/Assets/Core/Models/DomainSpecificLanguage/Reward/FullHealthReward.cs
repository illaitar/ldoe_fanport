// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FullHealthReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FullHealthReward : Reward
    {
        // PORTED_RVA: 0x46f3308
        public FullHealthReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f330c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (TryGetCharacterFromEntity(entity, out CharacterModel characterModel))
            {
                LimitedResource health = characterModel.Stats.Get<LimitedResource>("health");
                if (health.GetAmount() > 0.0)
                {
                    health.SetAmount(health.Maximum);
                }
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46f3488
        private bool TryGetCharacterFromEntity(IEntity entity, out CharacterModel characterModel)
        {
            if (entity is CharacterModel model)
            {
                characterModel = model;
                return true;
            }
            characterModel = entity.TryGet<CharacterModel>("character");
            return characterModel != null;
        }
    }
}
