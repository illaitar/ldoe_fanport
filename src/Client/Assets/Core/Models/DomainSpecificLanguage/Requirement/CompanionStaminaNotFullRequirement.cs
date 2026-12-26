// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CompanionStaminaNotFullRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CompanionStaminaNotFullRequirement : Requirement
    {
        private readonly string _companion;

        // PORTED_RVA: 0x474c6e0
        public CompanionStaminaNotFullRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
        }

        // PORTED_RVA: 0x474c794
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (!companions.TryResolveId(_companion, entity, out string companionId))
            {
                return false;
            }
            return companions.CanRestoreStamina(companionId);
        }

        // PORTED_RVA: 0x474c894
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (references.Companions.CanResolve(_companion))
            {
                return true;
            }
            logFunc(this, "unknown companion '" + _companion + "'");
            return false;
        }
    }
}
