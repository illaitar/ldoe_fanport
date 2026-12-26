// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.PaintCellController
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class PaintCellController : PriceStackBase
    {
        private string _currentStackId;
        private const string CountStr1 = "<color=#e02f1d>{0}</color>/{1}";
        private const string CountStr2 = "{0}/{1}";

        protected override string CurrentStackId
        {
            // PORTED_RVA: 0x5144754
            get => _currentStackId;
        }

        // PORTED_RVA: 0x514475c
        public void Draw(string stackId, int currentCount, int maxCount)
        {
            if (!InitedController)
            {
                return;
            }

            _currentStackId = stackId;
            _container.Root.SetSafeActive(true);
            string spriteId = _manager.References.InventoryStackViews[stackId].Sprite;
            _container.Icon.sprite = _manager.LoadManager.GetSprite(spriteId);
            _container.Icon.SetNativeSize();
            _container.CountLabel.text = string.Format(currentCount < maxCount ? CountStr1 : CountStr2, currentCount, maxCount);
        }

        // PORTED_RVA: 0x5144910
        public PaintCellController()
        {
        }
    }
}
