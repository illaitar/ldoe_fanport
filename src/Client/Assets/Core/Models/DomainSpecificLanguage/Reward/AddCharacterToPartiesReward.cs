// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddCharacterToPartiesReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddCharacterToPartiesReward : Reward
    {
        private readonly IList<string> _parties;

        // PORTED_RVA: 0x46d1688
        public AddCharacterToPartiesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _parties = descrNode.GetStringList("parties");
        }

        // PORTED_RVA: 0x46d1700
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            LocationModel location = character.Context.Location;
            foreach (string party in _parties)
            {
                location.AddToParty(party, character);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
