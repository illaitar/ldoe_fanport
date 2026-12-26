// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveCharacterFromPartiesReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveCharacterFromPartiesReward : Reward
    {
        private readonly IList<string> _parties;

        // PORTED_RVA: 0x4712744
        public RemoveCharacterFromPartiesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _parties = descrNode.GetStringList("parties");
        }

        // PORTED_RVA: 0x47127b8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            LocationModel location = character.Context.Location;
            foreach (string party in _parties)
            {
                location.RemoveFromParty(party, character);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
