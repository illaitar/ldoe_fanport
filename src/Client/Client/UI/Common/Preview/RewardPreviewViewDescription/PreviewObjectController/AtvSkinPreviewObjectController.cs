using Assets.Core.Manager;
using Client.Game.Battle.Transport.Atv;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class AtvSkinPreviewObjectController : TransportSkinPreviewObjectController<PreviewAtvRendererController>
    {
        public AtvSkinPreviewObjectController(GameManager manager, string skinId, Transform root)
            : base(manager, skinId, root)
        {
        }
    }
}
