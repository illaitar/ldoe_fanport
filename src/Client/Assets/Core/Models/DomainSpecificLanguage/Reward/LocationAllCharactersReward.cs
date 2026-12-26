// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationAllCharactersReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationAllCharactersReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x46ffe6c
        public LocationAllCharactersReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46fff04
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (CharacterModel character in entity.Get<Characters.Characters>("characters"))
            {
                _reward.Award(character, arguments);
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x47002cc
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "character";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
