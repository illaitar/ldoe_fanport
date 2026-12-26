// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.CharacterSkinDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Characters.Skins.Descriptions
{
    public class CharacterSkinDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5e54684
        public string BoolFlagId { get; }

        // PORTED_RVA: 0x5e5468c
        public HashSet<string> BodyParts { get; }

        // PORTED_RVA: 0x5e54694
        public IRequirement UnlockRequirement { get; }

        // PORTED_RVA: 0x5e5469c
        public int Priority { get; }

        // PORTED_RVA: 0x5e546a4
        public string PerkId { get; }

        // PORTED_RVA: 0x5e546ac
        public CharacterSkinDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Priority = descrNode.GetInt("priority", 0);
            BoolFlagId = descrNode.GetString("flag", string.Empty);
            BodyParts = descrNode.GetHashSetString("body_parts");
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("unlock_requirement"));
            PerkId = descrNode.GetString("perk_id", string.Empty);
        }
    }
}
