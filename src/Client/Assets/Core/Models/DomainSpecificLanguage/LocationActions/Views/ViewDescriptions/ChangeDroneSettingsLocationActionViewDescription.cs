// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ChangeDroneSettingsLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ChangeDroneSettingsLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4668ae0
        public IDictionary<string, object> Settings { get; }

        // PORTED_RVA: 0x4668ae8
        public ChangeDroneSettingsLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Settings = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("settings"));
        }
    }
}
