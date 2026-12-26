// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.GlobalMapLocationRequirementsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class GlobalMapLocationRequirementsDescription
    {
        public readonly Dictionary<string, LocationRequirementDescription> LocationRequirements;

        // PORTED_RVA: 0x50033d4
        public GlobalMapLocationRequirementsDescription(IDictionary<string, object> descrNode)
        {
            LocationRequirements = Description.CreateTypedDescriptions<LocationRequirementDescription>(descrNode);
        }
    }
}
