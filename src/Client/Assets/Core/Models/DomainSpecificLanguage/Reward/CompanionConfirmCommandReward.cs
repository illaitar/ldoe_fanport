// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionConfirmCommandReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionConfirmCommandReward : Reward
    {
        private readonly string _companion;
        private readonly string _command;

        // PORTED_RVA: 0x46cdf14
        public string Companion => _companion;

        // PORTED_RVA: 0x46cdf1c
        public string Command => _command;

        // PORTED_RVA: 0x46cdf24
        public CompanionConfirmCommandReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _command = descrNode.GetString("command", "");
        }

        // PORTED_RVA: 0x46cdff4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string companionId))
            {
                companions.Commands.Confirm(companionId, _command);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46ce120
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (references.Companions.HasCommand(_companion, _command))
            {
                return true;
            }
            logFunc(this, "companion '" + _companion + "' has no command '" + _command + "'");
            return false;
        }
    }
}
