// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryCellController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.IPointerEnterHandler, global::UnityEngine.EventSystems.IPointerExitHandler, global::UnityEngine.EventSystems.IDropHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IEndDragHandler
    {
        public global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer Container;
        protected global::Assets.Core.Manager.GameManager _manager;
        protected global::Assets.Core.Game.Dialogs.Inventory.IInventoryCellProxyController _proxyController;
        protected global::UnityEngine.Color _colorDefault;
        protected global::UnityEngine.Vector3 _scaleDefault;
        private bool _disabled;
        private global::UnityEngine.Vector2 _previousMousePositionNormalized;
        private bool _activeState;

        // PORTED_RVA: 0x5057a9c
        public event global::System.Action<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> OnSelected;

        public bool IsInitialized
        {
            // PORTED_RVA: 0x5057bfc
            get => _proxyController != null && _proxyController.IsInitialized;
        }

        public int InventoryIndex
        {
            // PORTED_RVA: 0x504b45c
            get => _proxyController.InventoryIndex;
        }

        public int InventoryCell
        {
            // PORTED_RVA: 0x504b500
            get => _proxyController.InventoryCellIndex;
        }

        public global::Assets.Core.Models.InventoryModels.IInventories Inventories
        {
            // PORTED_RVA: 0x504b3b8
            get => _proxyController.Inventories;
        }

        public global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell CellModel
        {
            // PORTED_RVA: 0x504e4b4
            get => _proxyController.CellModel;
        }

        public bool IsPointerEnter { get; private set; }

        public bool Highlighted
        {
            // PORTED_RVA: 0x5057cbc
            get => _proxyController.Highlighted;
        }

        public bool IsActive
        {
            // PORTED_RVA: 0x5057d60
            get => _activeState;
        }

        // PORTED_RVA: 0x5057d68
        public virtual void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int invetoryCell, int scrollTrigger = 25)
        {
            if (IsInitialized)
            {
                return;
            }
            if (Container.Icon != null)
            {
                _colorDefault = Container.Icon.color;
            }
            if (Container.IconTransform != null)
            {
                _scaleDefault = Container.IconTransform.localScale;
            }
            _manager = manager;
            SetProxyController(new global::Assets.Core.Game.Dialogs.Inventory.InventoryCellProxyController(this, _manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, invetoryCell, scrollTrigger));
        }

        // PORTED_RVA: 0x5058980
        public void SealedInit(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, int scrollTrigger = 25)
        {
            if (IsInitialized)
            {
                return;
            }
            if (Container.Icon != null)
            {
                _colorDefault = Container.Icon.color;
            }
            SetProxyController(new global::Assets.Core.Game.Dialogs.Inventory.InventorySealedCellProxyController(this, inventoryViewModel, inventories, scrollTrigger));
        }

        // PORTED_RVA: 0x5057790
        protected void SetProxyController(global::Assets.Core.Game.Dialogs.Inventory.IInventoryCellProxyController proxyController)
        {
            DisposeProxyController();
            _proxyController = proxyController;
            _proxyController.Init();
            _proxyController.Changed += OnProxyChanged;
        }

        // PORTED_RVA: 0x5058d0c
        public void SetTooltipAvailable(bool value)
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.SetTooltipAvailable(value);
        }

        // PORTED_RVA: 0x5058dc0
        private void OnProxyChanged()
        {
            SetActive(_activeState);
        }

        // PORTED_RVA: 0x5058ea4
        public void SetHighlight()
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.SetHighlight();
        }

        // PORTED_RVA: 0x5058f58
        public void SetHighlightEnabled(bool value)
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.SetHighlightEnabled(value);
        }

        // PORTED_RVA: 0x505900c
        public void ResetHighlight()
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.ResetHighlight();
        }

        // PORTED_RVA: 0x50590c0
        public void SetSelect(bool state)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.SetSelect(state);
        }

        // PORTED_RVA: 0x505917c
        public void SetEnabled(bool state)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.SetEnabled(state);
        }

        // PORTED_RVA: 0x5059238
        public void SetDisabledSprite(bool state)
        {
            _disabled = state;
            if (Container.Icon != null)
            {
                Container.Icon.sprite = state ? Container.DisabledSprite : Container.IconDefaultSprite;
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Icon, state ? Container.DisabledColor : _colorDefault);
                if (Container.UseNativeSize)
                {
                    Container.Icon.SetNativeSize();
                }
            }
            if (Container.IconTransform != null)
            {
                Container.IconTransform.localScale = state ? Container.DisabledScale : _scaleDefault;
            }
        }

        // PORTED_RVA: 0x5058dc8
        public void SetActive(bool state)
        {
            if (_disabled)
            {
                return;
            }
            _activeState = state;
            if (_proxyController == null)
            {
                InnerSetActive(state);
            }
            else
            {
                _proxyController.SetActive(state);
            }
        }

        // PORTED_RVA: 0x50593e8
        protected virtual void InnerSetActive(bool state)
        {
            if (!state)
            {
                Container.Background.sprite = Container.BlockedSprite;
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Background, Container.BlockedSpriteColor);
            }
            else
            {
                Container.Background.sprite = Container.InactiveSprite;
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Background, Container.InactiveSpriteColor);
            }
            Container.Background.raycastTarget = state;
            Container.Root.SetActive(true);
        }

        // PORTED_RVA: 0x50594cc
        public void SetRaycastActive(bool state)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.SetRaycastActive(state);
        }

        // PORTED_RVA: 0x5059588
        public void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnBeginDrag(eventData);
        }

        // PORTED_RVA: 0x5059644
        public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnDrag(eventData);
        }

        // PORTED_RVA: 0x5059700
        public void OnDrop(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnDrop(eventData);
        }

        // PORTED_RVA: 0x50597bc
        public void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnEndDrag(eventData);
        }

        // PORTED_RVA: 0x5059878
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnPointerDown(eventData);
        }

        // PORTED_RVA: 0x5059934
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnPointerUp(eventData);
        }

        // PORTED_RVA: 0x50599f0
        public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnPointerClick(eventData);
        }

        // PORTED_RVA: 0x5059aac
        public void OnPointerEnter(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            IsPointerEnter = true;
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnPointerEnter(eventData);
        }

        // PORTED_RVA: 0x5059b70
        public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            IsPointerEnter = false;
            if (_proxyController == null || _disabled)
            {
                return;
            }
            _proxyController.OnPointerExit(eventData);
        }

        // PORTED_RVA: 0x5056570
        public void CallSelected()
        {
            OnSelected?.Invoke(this);
        }

        // PORTED_RVA: 0x5059c30
        public void Show()
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.Show();
        }

        // PORTED_RVA: 0x5059cdc
        public void Hide()
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.Hide();
        }

        // PORTED_RVA: 0x5059d88
        public void Update()
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.Update();
        }

        // PORTED_RVA: 0x5059e34
        public override void Dispose()
        {
            if (_proxyController != null)
            {
                SetDisabledSprite(false);
            }
            DisposeProxyController();
        }

        // PORTED_RVA: 0x5058b90
        private void DisposeProxyController()
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.Changed -= OnProxyChanged;
            _proxyController.Dispose();
            _proxyController = null;
        }

        // PORTED_RVA: 0x5059e5c
        private bool IsInited()
        {
            return _proxyController != null;
        }

        // PORTED_RVA: 0x5059e6c
        public void UpdateNeedScroll()
        {
            if (_proxyController == null)
            {
                return;
            }
            _proxyController.UpdateNeedScroll();
        }

        // PORTED_RVA: 0x5057914
        public InventoryCellController()
        {
            _activeState = true;
        }
    }
}
