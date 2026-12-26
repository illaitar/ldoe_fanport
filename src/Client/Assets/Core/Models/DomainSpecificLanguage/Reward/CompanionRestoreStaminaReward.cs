// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionRestoreStaminaReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionRestoreStaminaReward : Reward
    {
        public const string TypeId = "companion_restore_stamina";
        private readonly string _companion;
        private readonly string _stat;
        private readonly string _analyticsReason;

        // PORTED_RVA: 0x46cea00
        public CompanionRestoreStaminaReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _stat = descrNode.GetString("stat", "");
            _analyticsReason = descrNode.GetString("analytics_reason", "");
        }

        // PORTED_RVA: 0x46ceb08
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string companionId))
            {
                double amount = string.IsNullOrEmpty(_stat)
                    ? companions.GetMissingStamina(companionId)
                    : companions.GetLevelStat(companionId, _stat);
                companions.RestoreStamina(companionId, amount, _analyticsReason);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46cec64
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!references.Companions.CanResolve(_companion))
            {
                logFunc(this, "companion '" + _companion + "' not found");
                return false;
            }
            if (!string.IsNullOrEmpty(_stat) && !references.Companions.HasStat(_companion, _stat))
            {
                logFunc(this, "companion '" + _companion + "' has no stat '" + _stat + "'");
                return false;
            }
            return true;
        }
    }
}
