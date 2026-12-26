// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveArgumentCharacterReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveArgumentCharacterReward : Reward
    {
        // PORTED_RVA: 0x4711718
        public RemoveArgumentCharacterReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x471171c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (arguments != null && arguments.ContainsKey("location_object") && arguments.GetObject("location_object") is CharacterModel character)
            {
                entity.Context.Location.Get<Characters.Characters>("characters").TryRemoveAvatar(character);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
