// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.NotifyActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class NotifyActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466b8f8
        public string Message { get; }

        // PORTED_RVA: 0x466b900
        public NotifyHudType Hud { get; }

        // PORTED_RVA: 0x466b908
        public NotifyActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Message = descrNode.GetString("message", string.Empty);
            Hud = (NotifyHudType)descrNode.GetInt("hud", 0);
        }
    }
}
