// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.UseTransportObjectLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class UseTransportObjectLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        // PORTED_RVA: 0x466f23c
        public string AudioId { get; }

        // PORTED_RVA: 0x466f244
        public int DefaultDialogTab { get; }

        // PORTED_RVA: 0x466f24c
        public UseTransportObjectLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AudioId = descrNode.GetString("audio_id", "sounds_interface_main_click");
            DefaultDialogTab = descrNode.GetInt("default_dialog_tab", 0);
        }
    }
}
