// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportInventoryRepairCellController
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportInventoryRepairCellController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public TransportInventoryRepairCellContainer Container;
        private GameManager _gameManager;
        private string _stackId;
        private StackDropController _dropController;
        private LimitedResource _healthResource;

        // PORTED_RVA: 0x508486c
        public void Init(GameManager manager, LimitedResource healthResource, string stackId, StackDropController dropController)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _gameManager = manager;
            _stackId = stackId;
            _dropController = dropController;
            _healthResource = healthResource;
            Container.Icon.sprite = _gameManager.LoadManager.GetSprite(_gameManager.References.InventoryStackViews[_stackId].Sprite);
            _dropController.OnDragBegin += OnDragBegin;
            _dropController.OnDragEnd += OnDragEnd;
        }

        // PORTED_RVA: 0x5084a58
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _dropController.OnDragBegin -= OnDragBegin;
            _dropController.OnDragEnd -= OnDragEnd;
            Container.DropAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x5084b80
        private void FinishAnimation(TweenAnimation animation, int healAmount)
        {
            Container.DropAnimation.StopAndReset();
            UiNotifyHudController hud = _gameManager.CacheManager.Take<UiNotifyHudController>(CacheType.Object, "ui_hud");
            hud.Init(_gameManager);
            hud.CachedTransform.position = Container.transform.position;
            hud.Show(string.Format("+{0}", healAmount), 26, 0f, 1.5f, NotifyHudType.Good);
        }

        // PORTED_RVA: 0x5084cd0
        private void OnDragEnd()
        {
            if (Container.Highlight.activeSelf)
            {
                Container.Highlight.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5084cf0
        private void OnDragBegin(IInventoryCell cell)
        {
            if (_healthResource.GetAmount() >= _healthResource.Maximum)
            {
                return;
            }
            bool active = cell.Stack.Id == _stackId;
            if (Container.Highlight.activeSelf != active)
            {
                Container.Highlight.SetActive(active);
            }
        }

        // PORTED_RVA: 0x5084e84
        public void CallOnRepaired(int healAmount)
        {
            if (healAmount <= 0)
            {
                return;
            }
            Container.DropAnimation.StopAndReset();
            Container.DropAnimation.AddOnFinish(animation => FinishAnimation(animation, healAmount));
            Container.DropAnimation.Play();
        }

        // PORTED_RVA: 0x5084fc0
        public void OnPointerDown(PointerEventData eventData)
        {
            RectTransform rect = (RectTransform)Container.Root.transform;
            _gameManager.ModelView.TooltipModelView.ShowSimpleStackTooltip(_stackId, rect.transform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x50850d4
        public void OnPointerUp(PointerEventData eventData)
        {
            _gameManager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5085100
        public TransportInventoryRepairCellController()
        {
        }
    }
}
