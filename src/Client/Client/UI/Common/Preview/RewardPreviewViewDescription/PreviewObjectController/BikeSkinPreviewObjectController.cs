using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class BikeSkinPreviewObjectController : TransportSkinPreviewObjectController<PreviewMotorcycleRendererController>
    {
        public BikeSkinPreviewObjectController(GameManager manager, string skinId, Transform root)
            : base(manager, skinId, root)
        {
        }
    }
}
