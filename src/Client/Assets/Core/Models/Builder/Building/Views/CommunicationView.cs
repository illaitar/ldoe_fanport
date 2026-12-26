// PORTED_CLASS: Assets.Core.Models.Builder.Building.Views.CommunicationView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building.Views
{
    public sealed class CommunicationView : Description.Description
    {
        // PORTED_RVA: 0x5ef9338
        public string UiIconSmall { get; }

        // PORTED_RVA: 0x5ef9340
        public CommunicationView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UiIconSmall = descrNode.GetString("ui_icon_small", string.Empty);
        }
    }
}
