// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ImpactsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class ImpactsReward : Reward
    {
        private readonly List<string> _impacts;

        // PORTED_RVA: 0x46f6d68
        public ImpactsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _impacts = descrNode.GetStringList("impacts");
        }

        // PORTED_RVA: 0x46f6ddc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel target = (CharacterModel)entity;
            Descriptions<CharacterImpactDescription> impacts = target.Context.References.CharacterImpacts.Impacts;
            foreach (string impactId in _impacts)
            {
                CharacterModel owner = arguments == null ? null : arguments.Get<CharacterModel>("character");
                impacts[impactId].Apply(target, owner);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
