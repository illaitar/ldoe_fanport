// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CompanionSkillUnlockedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CompanionSkillUnlockedRequirement : Requirement
    {
        public const string TypeId = "companion_skill_unlocked";

        private readonly string _companion;
        private readonly string _skill;

        // PORTED_RVA: 0x474c340
        public CompanionSkillUnlockedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _skill = descrNode.GetString("skill", "");
        }

        // PORTED_RVA: 0x474c42c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (!companions.TryResolveId(_companion, entity, out string companionId))
            {
                return false;
            }
            return companions.IsSkillUnlocked(companionId, _skill);
        }

        // PORTED_RVA: 0x474c530
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (references.Companions.HasSkill(_companion, _skill))
            {
                return true;
            }
            logFunc(this, "companion '" + _companion + "' has no skill '" + _skill + "'");
            return false;
        }
    }
}
