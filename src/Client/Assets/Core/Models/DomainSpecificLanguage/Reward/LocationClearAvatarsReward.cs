// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationClearAvatarsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationClearAvatarsReward : Reward
    {
        private readonly IRequirement _requirement;
        private readonly HashSet<string> _avatars = new HashSet<string>();

        // PORTED_RVA: 0x4700f28
        public LocationClearAvatarsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            foreach (string avatar in descrNode.GetStringList("avatars"))
            {
                _avatars.Add(avatar);
            }
        }

        // PORTED_RVA: 0x4701160
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Characters.Characters characters = entity.Get<Characters.Characters>("characters");
            List<string> toRemove = new List<string>();
            foreach (CharacterModel character in characters)
            {
                if (_avatars.Contains(character.AvatarDescription.Id) && _requirement.Check(character, arguments))
                {
                    character.States.Activate("cancel_action");
                    toRemove.Add(characters.GetIndex(character));
                }
            }
            foreach (string index in toRemove)
            {
                characters.RemoveItem(index);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
