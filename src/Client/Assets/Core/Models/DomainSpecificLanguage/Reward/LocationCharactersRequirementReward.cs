// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationCharactersRequirementReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationCharactersRequirementReward : Reward
    {
        private readonly IRequirement _requirement;
        private readonly IReward _reward;

        // PORTED_RVA: 0x47005d4
        public LocationCharactersRequirementReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _requirement = BuildDescription<IRequirement>(descrNode.GetNode("requirement"));
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x470073c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (CharacterModel character in entity.Get<Characters.Characters>("characters"))
            {
                if (_requirement.Check(character, arguments))
                {
                    _reward.Award(character, arguments);
                }
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4700b94
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "character";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
