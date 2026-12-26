// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDroneDefaultButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDroneDefaultButtonStateController : ButtonStateController<QuickUseDroneDefaultButtonModelState>
    {
        private readonly QuickButtonContainer _quickContainer;
        private readonly TagInventoryCell _equipInventoryCell;
        private IDurabilityInventoryStack _droneStack;

        // PORTED_RVA: 0x5845810
        public QuickUseDroneDefaultButtonStateController(QuickUseDroneDefaultButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _quickContainer = (QuickButtonContainer)Container;
            _quickContainer.SetDroneDurabilityVisibility(true);
            _equipInventoryCell = _battleController.CharacterModelView.Equip[state.SlotTag];
        }

        // PORTED_RVA: 0x58459a0
        protected override void OnInit()
        {
            base.OnInit();
            _equipInventoryCell.StackAdded += OnDroneStackAdded;
            _equipInventoryCell.StackRemoved += OnDroneStackRemoved;
            if (!_equipInventoryCell.IsEmpty())
            {
                OnDroneStackAdded(_equipInventoryCell, _equipInventoryCell.Stack);
            }

            RefreshButton();
        }

        // PORTED_RVA: 0x5845ea0
        protected override bool CanHandleUp()
        {
            return ReceivedPush;
        }

        // PORTED_RVA: 0x5845edc
        protected override void OnPush()
        {
            _quickContainer.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5845f64
        protected override void OnUp()
        {
            _quickContainer.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5845fcc
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x5845adc
        private void OnDroneStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            DetachDrone();
            if (!(stack is IDurabilityInventoryStack droneStack))
            {
                return;
            }

            _droneStack = droneStack;
            _droneStack.DurabilityChanged += OnDroneDurabilityChanged;
            _quickContainer.SetDroneDurabilityCount(_droneStack.GetMaximumDurability());
            RefreshButton();
        }

        // PORTED_RVA: 0x58460e4
        private void OnDroneStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            DetachDrone();
            RefreshButton();
        }

        // PORTED_RVA: 0x5845fd0
        private void DetachDrone()
        {
            if (_droneStack == null)
            {
                return;
            }

            _droneStack.DurabilityChanged -= OnDroneDurabilityChanged;
            _droneStack = null;
        }

        // PORTED_RVA: 0x58460fc
        private void OnDroneDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            _quickContainer.SetDroneDurability(stack.Durability);
        }

        // PORTED_RVA: 0x5845c90
        private void RefreshButton()
        {
            bool isEmpty = _equipInventoryCell.IsEmpty();
            _quickContainer.Root.SetSafeActive(!isEmpty);
            if (isEmpty)
            {
                return;
            }

            if (!(_equipInventoryCell.Stack is IDurabilityInventoryStack droneStack))
            {
                return;
            }

            string iconId = GetIconId();
            _quickContainer.Icon.sprite = Context.ManagerModelView.LoadManager.GetSprite(iconId);
            _quickContainer.CountLabel.text = string.Empty;
            _quickContainer.SetDroneMaxDurability(droneStack.GetMaximumDurability());
            _quickContainer.SetDroneDurability(droneStack.Durability);
        }

        // PORTED_RVA: 0x58461b8
        protected virtual string GetIconId()
        {
            return Context.References.InventoryStackViews[_equipInventoryCell.Stack.Id].Sprite;
        }

        // PORTED_RVA: 0x58462a8
        protected override void OnDispose()
        {
            DetachDrone();
            _quickContainer.RootTransform.localScale = Vector3.one;
            _quickContainer.SetDroneDurabilityVisibility(false);
            _equipInventoryCell.StackAdded -= OnDroneStackAdded;
            _equipInventoryCell.StackRemoved -= OnDroneStackRemoved;
        }
    }
}
