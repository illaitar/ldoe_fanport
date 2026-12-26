// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesGradeDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenariesGradeDescription : Description
    {
        public int CurrentMaxLevel { get; }
        public int NewMaxLevel { get; }
        public string BottomTip { get; }
        public string PerkTerm { get; }
        public string PerkNameTerm { get; }
        public string PerkIcon { get; }
        public IRequirement UnlockRequirement { get; }
        public string LockLabel { get; }

        // PORTED_RVA: 0x4fc81d8
        public NewMercenariesGradeDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            CurrentMaxLevel = descrNode.GetInt("current_max_level", 0);
            NewMaxLevel = descrNode.GetInt("new_max_level", 0);
            BottomTip = descrNode.GetString("bottom_tip", "");
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("unlock_requirement"));
            LockLabel = descrNode.GetString("lock_label", "");
            PerkTerm = descrNode.GetString("perk_term", "");
            PerkNameTerm = descrNode.GetString("perk_name_term", "");
            PerkIcon = descrNode.GetString("perk_icon", "");
        }
    }
}
