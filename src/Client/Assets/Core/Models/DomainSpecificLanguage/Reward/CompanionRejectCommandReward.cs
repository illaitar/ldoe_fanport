// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionRejectCommandReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionRejectCommandReward : Reward
    {
        private readonly string _companion;
        private readonly string _command;
        private readonly CompanionCommandResult? _reason;

        // PORTED_RVA: 0x46ce564
        public string Companion => _companion;

        // PORTED_RVA: 0x46ce56c
        public string Command => _command;

        // PORTED_RVA: 0x46ce574
        public CompanionRejectCommandReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _command = descrNode.GetString("command", "");
            _reason = descrNode.GetEnum<CompanionCommandResult>("reason");
        }

        // PORTED_RVA: 0x46ce690
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string companionId))
            {
                companions.Commands.Reject(companionId, _command, _reason.GetValueOrDefault(CompanionCommandResult.NoTarget));
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46ce7e4
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!references.Companions.HasCommand(_companion, _command))
            {
                logFunc(this, "companion '" + _companion + "' has no command '" + _command + "'");
                return false;
            }
            if (!_reason.HasValue || _reason.Value == CompanionCommandResult.Accepted)
            {
                logFunc(this, "command '" + _command + "' reject needs a known reason other than accepted");
                return false;
            }
            return true;
        }
    }
}
