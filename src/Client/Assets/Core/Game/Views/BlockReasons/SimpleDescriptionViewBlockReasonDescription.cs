// PORTED_CLASS: Assets.Core.Game.Views.BlockReasons.SimpleDescriptionViewBlockReasonDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using I2.Loc;

namespace Assets.Core.Game.Views.BlockReasons
{
    public class SimpleDescriptionViewBlockReasonDescription : ViewBlockReasonDescriptionBase<IRequirement>
    {
        // PORTED_RVA: 0x47f9ef0
        public SimpleDescriptionViewBlockReasonDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47f9f48
        public override string GetReasonDescriptionLocalized(Player player, Arguments args)
        {
            return LocalizationManager.GetTermTranslation(_description);
        }
    }
}
