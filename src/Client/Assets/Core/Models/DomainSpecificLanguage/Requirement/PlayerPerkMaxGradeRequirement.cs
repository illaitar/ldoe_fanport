// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerPerkMaxGradeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerPerks;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerPerkMaxGradeRequirement : Requirement
    {
        // PORTED_RVA: 0x4770430, 0x4770438
        public string Perk { get; private set; }

        // PORTED_RVA: 0x4770440
        public PlayerPerkMaxGradeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Perk = descrNode.GetString("perk", "");
        }

        // PORTED_RVA: 0x47704f0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            PlayerPerk perk = entity.Get<global::Assets.Core.Models.PlayerPerks.PlayerPerks>("perks")[Perk];
            return perk.CurrentGradeIndex == perk.Description.Grades.Count - 1;
        }
    }
}
