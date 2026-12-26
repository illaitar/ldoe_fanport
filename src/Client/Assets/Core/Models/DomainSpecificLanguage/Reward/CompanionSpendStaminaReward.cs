// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionSpendStaminaReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionSpendStaminaReward : Reward
    {
        public const string TypeId = "companion_spend_stamina";
        private readonly string _companion;
        private readonly string _stat;

        // PORTED_RVA: 0x46cee70
        public CompanionSpendStaminaReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _stat = descrNode.GetString("stat", "");
        }

        // PORTED_RVA: 0x46cef40
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string companionId))
            {
                companions.SpendStamina(companionId, _stat);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46cf068
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!references.Companions.CanResolve(_companion))
            {
                logFunc(this, "companion '" + _companion + "' not found");
                return false;
            }
            if (!references.Companions.HasStat(_companion, _stat))
            {
                logFunc(this, "companion '" + _companion + "' has no stat '" + _stat + "'");
                return false;
            }
            return true;
        }
    }
}
