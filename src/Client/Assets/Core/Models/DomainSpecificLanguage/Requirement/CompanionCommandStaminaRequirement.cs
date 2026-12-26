// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CompanionCommandStaminaRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CompanionCommandStaminaRequirement : Requirement
    {
        private readonly string _companion;
        private readonly string _command;

        // PORTED_RVA: 0x474ba78
        public CompanionCommandStaminaRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _command = descrNode.GetString("command", "");
        }

        // PORTED_RVA: 0x474bb64
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (!companions.TryResolveId(_companion, entity, out string companionId))
            {
                return false;
            }
            return companions.HasStaminaForCommand(companionId, _command);
        }

        // PORTED_RVA: 0x474bc68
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
