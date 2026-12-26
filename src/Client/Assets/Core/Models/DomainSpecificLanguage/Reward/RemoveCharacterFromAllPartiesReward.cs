// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveCharacterFromAllPartiesReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveCharacterFromAllPartiesReward : Reward
    {
        // PORTED_RVA: 0x4712504
        public RemoveCharacterFromAllPartiesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4712508
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            LocationModel location = character.Context.Location;
            foreach (string party in character.Parties)
            {
                location.RemoveFromParty(party, character);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
