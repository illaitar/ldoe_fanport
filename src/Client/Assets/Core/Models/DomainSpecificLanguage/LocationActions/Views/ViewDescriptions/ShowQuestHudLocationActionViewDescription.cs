// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.ShowQuestHudLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class ShowQuestHudLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466d7a8
        public string Message { get; }

        // PORTED_RVA: 0x466d7b0
        public string Sprite { get; }

        // PORTED_RVA: 0x466d7b8
        public ShowQuestHudLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Message = descrNode.GetString("message", string.Empty);
            Sprite = descrNode.GetString("sprite", string.Empty);
        }
    }
}
