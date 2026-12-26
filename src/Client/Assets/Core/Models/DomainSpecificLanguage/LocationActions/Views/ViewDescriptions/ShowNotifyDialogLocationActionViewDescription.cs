// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ShowNotifyDialogLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ShowNotifyDialogLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466d594
        public bool ShowOnActionStart { get; }

        // PORTED_RVA: 0x466d59c
        public string Sprite { get; }

        // PORTED_RVA: 0x466d5a4
        public string CaptionTerm { get; }

        // PORTED_RVA: 0x466d5ac
        public ShowNotifyDialogLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CaptionTerm = descrNode.GetString("caption_term", string.Empty);
            Sprite = descrNode.GetString("sprite", string.Empty);
            ShowOnActionStart = descrNode.GetBool("show_on_action_start");
        }
    }
}
