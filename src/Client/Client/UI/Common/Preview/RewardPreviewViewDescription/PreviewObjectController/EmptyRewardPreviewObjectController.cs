using Assets.Core.Any;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class EmptyRewardPreviewObjectController : BaseCoreController, IPreviewObjectController, IController
    {
        public EmptyRewardPreviewObjectController(GameManager manager, Transform root)
        {
        }

        protected override void OnActivate()
        {
        }

        protected override void OnDeactivate()
        {
        }
    }
}
