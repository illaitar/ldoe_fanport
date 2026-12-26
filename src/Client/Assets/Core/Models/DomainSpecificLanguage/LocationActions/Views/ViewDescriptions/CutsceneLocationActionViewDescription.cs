// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.CutsceneLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public sealed class CutsceneLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x4669b80
        public ICutsceneResponseDescription Response { get; }

        // PORTED_RVA: 0x4669b88
        public CutsceneLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Response = BuildTypedDescription<ICutsceneResponseDescription>(descrNode.TryGetNode("response"));
        }
    }
}
