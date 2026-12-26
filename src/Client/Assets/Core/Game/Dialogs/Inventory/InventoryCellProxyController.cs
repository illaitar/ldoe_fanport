// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCellProxyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryCellProxyController : global::Assets.Core.Game.Dialogs.Inventory.IInventoryCellProxyController
    {
        protected global::Assets.Core.Manager.GameManager _manager;
        protected bool _isActive;
        protected global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _inventoryCell;
        protected global::UnityEngine.Color _defaultColor;
        private static bool _scrolling;
        private readonly int _scrollTrigger;
        private readonly global::UnityEngine.Color _baseColor;
        private readonly global::UnityEngine.Vector3 _defaultPosition;
        private global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack _inventoryStack;
        private global::Assets.Core.Game.Dialogs.Inventory.StackControllers.IStackController _stackController;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;
        private global::Assets.Core.Game.Dialogs.Inventory.StackControllers.IInventoryCellElementalModifierController _elementalModifierController;
        private bool _needScroll;
        protected bool _highlighted;
        private bool _highlightEnabled;
        private long _lastTs;
        private global::Assets.Core.Game.Dialogs.Inventory.ICellProxyPointerEventsHandlerVariant _pointerEventsHandler;
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver _activeRequirementObserver;

        // PORTED_RVA: 0x5059fd4
        public event global::System.Action Changed;

        public bool IsInitialized
        {
            // PORTED_RVA: 0x505a10c
            get;
            // PORTED_RVA: 0x505a114
            private set;
        }

        public int InventoryIndex
        {
            // PORTED_RVA: 0x505a11c
            get;
        }

        public int InventoryCellIndex
        {
            // PORTED_RVA: 0x505a124
            get;
        }

        public global::Assets.Core.Models.InventoryModels.IInventories Inventories
        {
            // PORTED_RVA: 0x505a12c
            get;
        }

        public global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer Container
        {
            // PORTED_RVA: 0x505a134
            get;
        }

        public global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell CellModel
        {
            // PORTED_RVA: 0x505a13c
            get => _inventoryCell;
        }

        public bool Highlighted
        {
            // PORTED_RVA: 0x505a144
            get => _highlighted;
        }

        // PORTED_RVA: 0x5057f98
        public InventoryCellProxyController(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int inventoryCellIndex, int scrollTrigger = 25)
        {
            Changed = delegate { };
            _elementalModifierController = global::Assets.Core.Game.Dialogs.Inventory.StackControllers.EmptyCellElementalModifierController.Instance;
            _highlightEnabled = true;
            Container = cellController.Container;
            _inventoryViewModel = inventoryViewModel;
            InventoryIndex = inventoryIndex;
            InventoryCellIndex = inventoryCellIndex;
            Inventories = inventories;
            _manager = manager;
            _inventoryCell = inventoryCell;
            _scrollTrigger = scrollTrigger;
            _inventoryStack = inventoryCell.Stack;
            _inventoryCell.StackAdded += InventoryCellOnStackAdded;
            _inventoryCell.StackRemoved += InventoryCellOnStackRemoved;
            global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement activeReq = _inventoryCell.Description.ActiveRequirement;
            _activeRequirementObserver = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver>(activeReq.Type, _inventoryCell.Entity, activeReq);
            _activeRequirementObserver.Changed += OnCellActiveRequirementChanged;
            _activeRequirementObserver.Attach();
            _inventoryViewModel.CurrentDragBegin.Selected += OnStackDragBegin;
            _inventoryViewModel.CurrentDragEnd.Selected += OnStackDragEnd;
            _inventoryViewModel.IsOpened.Selected += OnOpenStateChanged;
            if (Container.IconTransform != null)
            {
                _defaultPosition = Container.IconTransform.localPosition;
            }
            _defaultColor = Container.Icon.color;
            _baseColor = new global::UnityEngine.Color(_defaultColor.r, _defaultColor.g, _defaultColor.b, 1f);
            _pointerEventsHandler = global::Assets.Core.Game.Dialogs.Inventory.CellProxyPointerHandlersFactory.GetPointerEventsHandler(_manager, _inventoryCell, cellController, Container, _inventoryViewModel);
            UpdateNeedScroll();
        }

        // PORTED_RVA: 0x505a204
        public void Init()
        {
            IsInitialized = true;
            _elementalModifierController.Activate();
            UpdateStackController();
            UpdateElementalController();
        }

        // PORTED_RVA: 0x505a2d8
        public void SetTooltipAvailable(bool value)
        {
            _pointerEventsHandler.SetTooltipAvailable(value);
        }

        // PORTED_RVA: 0x505a384
        protected virtual void OnStackDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (!_isActive || self.Item == null)
            {
                return;
            }
            TrySetCross(self.Item, _inventoryCell);
            if (_inventoryCell is global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell tagCell && newItem != null && !newItem.IsEmpty())
            {
                if (!Inventories.CheckTheInteraction(newItem.Stack))
                {
                    return;
                }
                if (!newItem.Stack.GetDescription().Tags.Contains(tagCell.Tag))
                {
                    return;
                }
                if (!tagCell.Check(newItem.Stack))
                {
                    return;
                }
                if (_inventoryCell.IsEmpty() || _inventoryCell.Stack.Id != newItem.Stack.Id || Inventories.GetStackMaxAmountInCell(_inventoryCell.Stack) > _inventoryCell.Stack.GetAmount())
                {
                    SetHighlight();
                }
            }
        }

        // PORTED_RVA: 0x505a6c0
        private void TrySetCross(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellFrom, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellTo)
        {
            if (Container.CrossIconState != null && !CheckCanDragItem(cellFrom, cellTo))
            {
                Container.CrossIconState.State = 1;
            }
        }

        // PORTED_RVA: 0x505a784
        private bool CheckCanDragItem(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellFrom, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellTo)
        {
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom = _inventoryViewModel.Slots[cellFrom];
            return slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, cellFrom.CellIndex, Inventories, cellTo.InventoryIndex, cellTo.CellIndex);
        }

        // PORTED_RVA: 0x505aa30
        private void ResetCross()
        {
            if (Container.CrossIconState != null)
            {
                Container.CrossIconState.State = 0;
            }
        }

        // PORTED_RVA: 0x505aacc
        public void SetHighlightEnabled(bool value)
        {
            _highlightEnabled = value;
        }

        // PORTED_RVA: 0x505aad4
        public virtual void SetHighlight()
        {
            if (!_highlightEnabled)
            {
                return;
            }
            _highlighted = true;
            if (Container.Highlight != null)
            {
                Container.Highlight.gameObject.SetActive(true);
            }
            else if (Container.HighlightSprite != null)
            {
                Container.Background.sprite = Container.HighlightSprite;
                if (Container.Background != null)
                {
                    Container.Background.color = Container.HighlightSpriteColor;
                }
            }
        }

        // PORTED_RVA: 0x505abe8
        private void OnStackDragEnd(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            ResetHighlight();
            ResetCross();
        }

        // PORTED_RVA: 0x505ac0c
        private void OnOpenStateChanged(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<bool> self, bool oldValue, bool newValue)
        {
            if (!newValue)
            {
                ResetHighlight();
            }
        }

        // PORTED_RVA: 0x505ac24
        public virtual void ResetHighlight()
        {
            if (!_isActive || !_highlighted)
            {
                return;
            }
            _highlighted = false;
            if (Container.Highlight != null)
            {
                Container.Highlight.gameObject.SetActive(false);
            }
            else if (_inventoryViewModel.CurrentSelected.Item != _inventoryCell)
            {
                ResetBackground();
            }
        }

        // PORTED_RVA: 0x505ae80
        private void InventoryCellOnStackRemoved(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            UpdateCell();
            Changed.Invoke();
        }

        // PORTED_RVA: 0x505aed4
        private void InventoryCellOnStackAdded(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            _inventoryStack = stack;
            UpdateCell();
            Changed.Invoke();
        }

        // PORTED_RVA: 0x505a2c0
        private void UpdateCell()
        {
            UpdateStackController();
            UpdateElementalController();
        }

        // PORTED_RVA: 0x505b774
        private void UpdateElementalController()
        {
            _elementalModifierController.Deactivate();
            _elementalModifierController = BuildElementalCellController();
            _elementalModifierController.Activate();
            _elementalModifierController.Show();
        }

        // PORTED_RVA: 0x505b910
        private global::Assets.Core.Game.Dialogs.Inventory.StackControllers.IInventoryCellElementalModifierController BuildElementalCellController()
        {
            if (_inventoryCell.IsEmpty())
            {
                return global::Assets.Core.Game.Dialogs.Inventory.StackControllers.EmptyCellElementalModifierController.Instance;
            }
            if (!global::Assets.Core.Extensions.InventoryExtensions.TryGetWeapon(_inventoryStack.Id, _manager.References, out _))
            {
                return new global::Assets.Core.Game.Dialogs.Inventory.StackControllers.ItemCellElementalModifierController(Container, _manager, _inventoryStack);
            }
            return new global::Assets.Core.Game.Dialogs.Inventory.StackControllers.WeaponCellElementalModifierController(Container, _manager, _inventoryStack);
        }

        // PORTED_RVA: 0x505af18
        private void UpdateStackController()
        {
            if (!_inventoryCell.IsEmpty())
            {
                _stackController = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Dialogs.Inventory.StackControllers.IStackController>(_inventoryStack.Type, _manager, _inventoryViewModel, Container, _inventoryStack);
                _stackController.Activate();
                _stackController.SetStackMaxAmount(Inventories.GetStackMaxAmountInCell(_inventoryStack));
                _stackController.InitStackBehaviours(_inventoryCell.Entity);
                _stackController.Show();
                _stackController.Update(_inventoryCell, 0.0);
                SetEnabled(true);
                return;
            }
            if (_stackController != null)
            {
                _stackController.Hide();
                _stackController.DisposeStackBehaviours(_inventoryCell.Entity);
                _stackController.Deactivate();
            }
            _stackController = null;
            _inventoryStack = null;
            if (_inventoryViewModel.CurrentSelected.Item == _inventoryCell)
            {
                _inventoryViewModel.CurrentSelected.Item = null;
            }
            if (_inventoryViewModel.CurrentContextMenu.Item == _inventoryCell)
            {
                _inventoryViewModel.CurrentContextMenu.Item = null;
            }
            ResetBackground();
            UpdateCellDefault(false);
        }

        // PORTED_RVA: 0x505bde8
        public void SetSelect(bool state)
        {
            if (state)
            {
                Container.Background.sprite = Container.ActiveSprite;
                if (Container.Background != null)
                {
                    Container.Background.color = Container.ActiveSpriteColor;
                }
            }
            else
            {
                ResetBackground();
            }
        }

        // PORTED_RVA: 0x505ad0c
        private void ResetBackground()
        {
            if (_stackController == null)
            {
                Container.Background.sprite = Container.InactiveSprite;
                if (Container.Background != null)
                {
                    Container.Background.color = Container.InactiveSpriteColor;
                }
            }
            else
            {
                Container.Background.sprite = _stackController.BackgroundSprite;
                if (Container.Background != null)
                {
                    Container.Background.color = _stackController.BackgroundSpriteColor;
                }
            }
        }

        // PORTED_RVA: 0x505be40
        public virtual void SetEnabled(bool state)
        {
            if (_stackController == null)
            {
                ResetBackground();
            }
            else
            {
                _stackController.SetEnabled(state);
            }
            _elementalModifierController.SetEnabled(state);
            UpdateCellDefault(_stackController != null && state);
        }

        // PORTED_RVA: 0x505bb48
        private void UpdateCellDefault(bool cellEnabled)
        {
            if (!cellEnabled)
            {
                if (Container.IconTransform != null)
                {
                    Container.IconTransform.localPosition = global::UnityEngine.Vector3.zero;
                }
                bool hasDefaultSprite = Container.IconDefaultSprite != null;
                if (hasDefaultSprite)
                {
                    Container.Icon.sprite = Container.IconDefaultSprite;
                    if (Container.UseNativeSize)
                    {
                        Container.Icon.SetNativeSize();
                    }
                }
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Icon, _defaultColor);
                Container.Icon.enabled = hasDefaultSprite;
            }
            else
            {
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Icon, _baseColor);
                if (Container.IconTransform != null)
                {
                    Container.IconTransform.localPosition = _defaultPosition;
                }
            }
            if (Container.ActiveState != null)
            {
                Container.ActiveState.State = cellEnabled ? 1 : 0;
            }
            if (Container.DefaultLabel != null)
            {
                Container.DefaultLabel.gameObject.SetActive(!cellEnabled);
            }
        }

        // PORTED_RVA: 0x505bf90
        public virtual void SetActive(bool state)
        {
            if (!state || !_inventoryCell.CheckActive(_manager.EntityContext.Arguments))
            {
                Container.Background.sprite = Container.BlockedSprite;
                global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Background, Container.BlockedSpriteColor);
                _isActive = false;
            }
            else
            {
                ResetBackground();
                _isActive = true;
            }
            Container.Root.SetActive(true);
            bool isTransparent = !_isActive || _inventoryCell.IsEmpty();
            Container.SetIconAlphaState(isTransparent);
            Container.Background.raycastTarget = _isActive;
        }

        // PORTED_RVA: 0x505c1b0
        private void UpdateActiveState()
        {
            SetActive(_isActive);
        }

        // PORTED_RVA: 0x505c180
        public void SetRaycastActive(bool state)
        {
            Container.Background.raycastTarget = state;
        }

        // PORTED_RVA: 0x505c1c4
        public virtual void OnBeginDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_isActive || !CanDrag(eventData) || !_inventoryCell.IsRemovable())
            {
                return;
            }
            _pointerEventsHandler.HideTooltip();
            TryScroll(eventData);
            if (_scrolling)
            {
                return;
            }
            if (!_inventoryCell.IsEmpty())
            {
                _manager.SoundManager.PlaySound("sounds_interfce_drag");
            }
            _inventoryViewModel.CurrentDragBegin.Item = _inventoryCell.IsEmpty() ? null : _inventoryCell;
        }

        // PORTED_RVA: 0x505c508
        private void TryScroll(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_needScroll)
            {
                return;
            }
            global::UnityEngine.Vector2 dir = eventData.delta;
            dir.Normalize();
            float angle = global::Extensions.Vector2Extension.Angle(dir);
            if ((angle >= 0f && angle <= 20f) || (angle >= 160f && angle <= 200f) || (angle >= 340f && angle <= 360f))
            {
                _inventoryViewModel.ScrollDragBegin.Item = eventData;
                _manager.ModelView.TooltipModelView.HideTooltip();
                _scrolling = true;
            }
        }

        // PORTED_RVA: 0x505c63c
        public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_isActive || !CanDrag(eventData))
            {
                return;
            }
            if (_scrolling)
            {
                _inventoryViewModel.ScrollDrag.Item = eventData;
            }
            else if (_inventoryCell.IsEmpty())
            {
                if (_inventoryViewModel.CurrentDrag.Item != null)
                {
                    _inventoryViewModel.CurrentDragEnd.Item = _inventoryCell;
                }
            }
            else
            {
                _inventoryViewModel.CurrentDrag.Item = eventData;
            }
        }

        // PORTED_RVA: 0x505c7d4
        public void OnDrop(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_isActive || _scrolling)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds_interfce_drop");
            _inventoryViewModel.CurrentDrop.Item = _inventoryCell;
        }

        // PORTED_RVA: 0x505c898
        public virtual void OnEndDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!CanDrag(eventData))
            {
                return;
            }
            if (!_scrolling)
            {
                _inventoryViewModel.CurrentDragEnd.Item = _inventoryCell;
                _inventoryViewModel.CurrentDrag.Item = null;
            }
            else
            {
                _inventoryViewModel.ScrollDragEnd.Item = eventData;
                _scrolling = false;
            }
            SetActive(_isActive);
        }

        // PORTED_RVA: 0x505c480
        private bool CanDrag(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
            {
                return true;
            }
            global::Assets.Core.Manager.LdoePlatform platform = global::Assets.Core.Any.Platform.CurrentLdoePlatform;
            return platform == global::Assets.Core.Manager.LdoePlatform.Mobile || platform == global::Assets.Core.Manager.LdoePlatform.Support || platform == global::Assets.Core.Manager.LdoePlatform.UITest;
        }

        // PORTED_RVA: 0x505c9ac
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_isActive && !_inventoryCell.IsEmpty())
            {
                _pointerEventsHandler.OnPointerDown(eventData);
            }
        }

        // PORTED_RVA: 0x505cae8
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_isActive)
            {
                _pointerEventsHandler.OnPointerUp(eventData);
            }
        }

        // PORTED_RVA: 0x505cba8
        public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_isActive && !_scrolling)
            {
                _pointerEventsHandler.OnPointerClick(eventData);
            }
        }

        // PORTED_RVA: 0x505cc88
        public void OnPointerEnter(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_isActive && !_inventoryCell.IsEmpty() && !_scrolling)
            {
                _pointerEventsHandler.OnPointerEnter(eventData);
            }
        }

        // PORTED_RVA: 0x505cde8
        public void OnPointerExit(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_isActive && !_inventoryCell.IsEmpty() && !_scrolling)
            {
                _pointerEventsHandler.OnPointerExit(eventData);
            }
        }

        // PORTED_RVA: 0x505cf48
        public void Update()
        {
            if (_isActive)
            {
                long now = (long)_manager.TsNow.Now;
                long delta = now - _lastTs;
                if (delta != 0)
                {
                    if (_stackController != null)
                    {
                        _stackController.Update(_inventoryCell, delta);
                    }
                    _lastTs = now;
                }
            }
        }

        // PORTED_RVA: 0x505d0c4
        public void Show()
        {
            if (_stackController != null)
            {
                _stackController.Show();
            }
            _elementalModifierController.Show();
        }

        // PORTED_RVA: 0x505d1dc
        public void Hide()
        {
            if (_stackController != null)
            {
                _stackController.Hide();
            }
            _elementalModifierController.Hide();
        }

        // PORTED_RVA: 0x505a14c
        public void UpdateNeedScroll()
        {
            _needScroll = Inventories.CellsCount() > _scrollTrigger;
        }

        // PORTED_RVA: 0x505d2f8
        private void OnCellActiveRequirementChanged(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            Changed.Invoke();
        }

        // PORTED_RVA: 0x505aeb4
        private void CallChanged()
        {
            Changed.Invoke();
        }

        // PORTED_RVA: 0x505d318
        public virtual void Dispose()
        {
            global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Icon, _defaultColor);
            ResetHighlight();
            ResetCross();
            _elementalModifierController.Deactivate();
            _inventoryViewModel.CurrentDragBegin.Selected -= OnStackDragBegin;
            _inventoryViewModel.CurrentDragEnd.Selected -= OnStackDragEnd;
            _inventoryViewModel.IsOpened.Selected -= OnOpenStateChanged;
            if (_stackController != null)
            {
                _stackController.DisposeStackBehaviours(_inventoryCell.Entity);
                _stackController.Deactivate();
            }
            _stackController = null;
            if (_inventoryCell != null)
            {
                _inventoryCell.StackAdded -= InventoryCellOnStackAdded;
                _inventoryCell.StackRemoved -= InventoryCellOnStackRemoved;
            }
            _activeRequirementObserver.Detach();
            _activeRequirementObserver.Changed -= OnCellActiveRequirementChanged;
            _activeRequirementObserver = null;
            _inventoryCell = null;
            if (Container.IconTransform != null)
            {
                Container.IconTransform.localPosition = _defaultPosition;
            }
            if (Container.DefaultLabel != null)
            {
                Container.DefaultLabel.enabled = false;
            }
            if (_pointerEventsHandler != null)
            {
                _pointerEventsHandler.Dispose();
                _pointerEventsHandler = null;
            }
            _inventoryViewModel = null;
            _manager = null;
            IsInitialized = false;
        }

        // PORTED_RVA: 0x505dab0
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _scrolling = false;
        }
    }
}
