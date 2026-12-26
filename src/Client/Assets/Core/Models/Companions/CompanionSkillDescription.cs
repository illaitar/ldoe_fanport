// PORTED_CLASS: Assets.Core.Models.Companions.CompanionSkillDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionSkillDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x44f7504
        public int UnlockRank { get; }

        // PORTED_RVA: 0x44f750c
        public string Weapon { get; }

        // PORTED_RVA: 0x44f7514
        public string SpecialAttackWeapon { get; }

        // PORTED_RVA: 0x44f751c
        public string SpecialAttackChanceStat { get; }

        // PORTED_RVA: 0x44f6a6c
        public CompanionSkillDescription(string id, int unlockRank, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UnlockRank = unlockRank;
            Weapon = descrNode.GetString("weapon", string.Empty);
            IDictionary<string, object> specialAttackNode = descrNode.TryGetNode("special_attack");
            SpecialAttackWeapon = specialAttackNode.GetString("weapon", string.Empty);
            SpecialAttackChanceStat = specialAttackNode.GetString("chance_stat", string.Empty);
        }
    }
}
