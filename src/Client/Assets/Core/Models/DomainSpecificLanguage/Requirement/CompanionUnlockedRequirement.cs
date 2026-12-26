// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CompanionUnlockedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CompanionUnlockedRequirement : Requirement
    {
        private readonly string _companion;

        // PORTED_RVA: 0x474c974
        public CompanionUnlockedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
        }

        // PORTED_RVA: 0x474ca28
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Companions.IsUnlocked(_companion);
        }

        // PORTED_RVA: 0x474caec
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!string.IsNullOrEmpty(_companion) && references.Companions.CanResolve(_companion))
            {
                return true;
            }
            logFunc(this, "unknown companion '" + _companion + "'");
            return false;
        }
    }
}
