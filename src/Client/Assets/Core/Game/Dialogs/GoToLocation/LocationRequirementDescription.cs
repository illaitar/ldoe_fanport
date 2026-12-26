// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationRequirementDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public class LocationRequirementDescription : TypedDescription
    {
        // PORTED_RVA: 0x5003464
        public string Description { get; }

        // PORTED_RVA: 0x500346c
        public string ButtonLabel { get; }

        // PORTED_RVA: 0x5003474
        public bool AutoPassAllowed { get; }

        // PORTED_RVA: 0x500347c
        public LocationRequirementDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Description = descrNode.GetString("description", string.Empty);
            ButtonLabel = descrNode.GetString("button_label", string.Empty);
            AutoPassAllowed = descrNode.GetBool("auto_pass", false);
        }
    }
}
