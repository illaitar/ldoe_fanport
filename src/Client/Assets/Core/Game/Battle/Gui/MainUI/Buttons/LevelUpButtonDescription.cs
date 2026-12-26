// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.LevelUpButtonDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class LevelUpButtonDescription : Description
    {
        // PORTED_RVA: 0x4d0811c
        public IRequirement LevelUpAvailable { get; }

        // PORTED_RVA: 0x4d07998
        public LevelUpButtonDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            LevelUpAvailable = BuildTypedDescription<IRequirement>(descrNode.GetNode("level_up_available"));
        }
    }
}
