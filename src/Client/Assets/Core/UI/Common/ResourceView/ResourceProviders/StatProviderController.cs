using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.UI.Common.ResourceView.ResourceProviders
{
    public class StatProviderController : ResourceProviderController
    {
        // PORTED_RVA: 0x53e6f48
        public StatProviderController(IResource resource)
            : base(resource)
        {
        }

        // PORTED_RVA: 0x53e6f78
        public override Sprite GetIcon(LoadManager loadManager)
        {
            return loadManager.GetSprite(References.Instance.StatsViewDescriptions[Id].Icon);
        }
    }
}
