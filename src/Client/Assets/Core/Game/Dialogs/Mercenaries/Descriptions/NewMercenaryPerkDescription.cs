// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryPerkDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryPerkDescription : Description
    {
        public string Icon { get; }
        public string Name { get; }
        public string Description { get; }
        public IRequirement Requirement { get; }
        public string UnlockTerm { get; }
        public IAmount UnlockTermAmount { get; }
        public string ActivePassiveTypeTerm { get; }
        public bool ShowCooldown { get; }
        public IAmount CooldownAmount { get; }

        // PORTED_RVA: 0x4fc9750
        public NewMercenaryPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            UnlockTerm = descrNode.GetString("unlock_term", "");
            UnlockTermAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("unlock_term_amount", (object)0));
            ActivePassiveTypeTerm = descrNode.GetString("active_passive_type_term", "");
            ShowCooldown = descrNode.GetBool("show_cooldown", false);
            CooldownAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("cooldown_amount", (object)0));
        }
    }
}
