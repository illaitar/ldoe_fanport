// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionExhaustReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionExhaustReward : Reward
    {
        private readonly string _companion;

        // PORTED_RVA: 0x46ce2d0
        public CompanionExhaustReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
        }

        // PORTED_RVA: 0x46ce360
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string companionId))
            {
                companions.Exhaust(companionId);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46ce484
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (references.Companions.CanResolve(_companion))
            {
                return true;
            }
            logFunc(this, "companion '" + _companion + "' not found");
            return false;
        }
    }
}
