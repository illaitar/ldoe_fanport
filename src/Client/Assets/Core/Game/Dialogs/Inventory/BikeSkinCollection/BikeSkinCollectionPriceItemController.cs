// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection.BikeSkinCollectionPriceItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.BikeSkinCollection
{
    public class BikeSkinCollectionPriceItemController : ControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
    {
        public BikeSkinCollectionPriceItemContainer Container;
        private GameManager _manager;

        // PORTED_RVA: 0x51622f8
        // PORTED_RVA: 0x5162300
        public string StackId { get; private set; }

        // PORTED_RVA: 0x5160f4c
        public void Init(GameManager manager, string stackId)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            StackId = stackId;
            Container.Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[StackId].Sprite);
            Container.Icon.SetNativeSize();
            CallInited();
        }

        // PORTED_RVA: 0x5161070
        public void UpdateCount(int current, int max, bool animate)
        {
            Container.Count.text = string.Format("{0}/{1}", current, max);
            Container.Count.color = current == max
                ? new Color32(94, 255, 94, 150)
                : new Color32(255, 255, 255, 150);
            if (animate)
            {
                Container.ScaleAnimation.StopAndReset();
                Container.ScaleAnimation.Play();
            }
        }

        // PORTED_RVA: 0x5162308
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                StackId,
                Container.CellTransform.position,
                Vector3.up * Container.CellTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x5162424
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5162450
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Container.ScaleAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x5162490
        public BikeSkinCollectionPriceItemController()
        {
        }
    }
}
