// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Collection.CollectionItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.BattlerGarage.Collection.CollectionItem;
using Assets.Core.Models.Builder.Collections;

namespace Assets.Core.Game.Dialogs.Inventory.Collection
{
    public class CollectionItemController : BaseCollectionItemController
    {
        private const string CountStr = "<color=#c83223ff>{0}</color>/{1}";
        private const string CompleteCountStr = "{0}/{1}";

        private CollectionItemHudController _itemHudController;

        // PORTED_RVA: 0x51467a8
        protected override void OnInit()
        {
            _itemHudController = new CollectionItemHudController(_manager, Container.ScaleAnimation, Container.RootTransform);
            _itemHudController.Activate();
            _itemHudController.UpdateCollection(_collection, _itemId);
        }

        // PORTED_RVA: 0x5146860
        protected override void CollectionOnCollectionItemChanged(IBuildingCollection collection, string stackId, int oldAmount, int newAmount)
        {
            if (stackId != _itemId)
            {
                return;
            }
            UpdateState(newAmount);
        }

        // PORTED_RVA: 0x51468ac
        protected override bool UpdateState(int newAmount)
        {
            bool complete = base.UpdateState(newAmount);
            int maxCount = _maxCount.GetValue();
            int clamped = newAmount < maxCount ? newAmount : maxCount;
            Container.CountLabel.text = string.Format(complete ? CompleteCountStr : CountStr, clamped, maxCount);
            return complete;
        }

        // PORTED_RVA: 0x51469b8
        protected override void OnDispose()
        {
            _itemHudController?.Deactivate();
        }

        // PORTED_RVA: 0x51469cc
        public CollectionItemController()
        {
        }
    }
}
