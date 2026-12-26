// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDefaultButtonStateController
using System.Globalization;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDefaultButtonStateController : ButtonStateController<QuickDefaultButtonModelState>
    {
        private readonly TagInventoryCell _equipInventoryCell;
        private readonly QuickButtonContainer _quickContainer;

        // PORTED_RVA: 0x5843f08
        public QuickUseDefaultButtonStateController(QuickDefaultButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _quickContainer = (QuickButtonContainer)Container;
            _equipInventoryCell = _battleController.CharacterModelView.Equip[state.SlotTag];
            _equipInventoryCell.StackAdded += EquipInventoryCellOnStackAdded;
            _equipInventoryCell.StackRemoved += EquipInventoryCellOnStackRemoved;
            if (!_equipInventoryCell.IsEmpty())
            {
                _equipInventoryCell.Stack.AmountChanged += StackOnAmountChanged;
            }
        }

        // PORTED_RVA: 0x5844230
        protected override void OnInit()
        {
            base.OnInit();
            UpdateButton();
        }

        // PORTED_RVA: 0x584454c
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x58445f8
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x5844684
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x5844688
        private void EquipInventoryCellOnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            stack.AmountChanged += StackOnAmountChanged;
            UpdateButton();
        }

        // PORTED_RVA: 0x5844784
        private void EquipInventoryCellOnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            stack.AmountChanged -= StackOnAmountChanged;
            UpdateButton();
        }

        // PORTED_RVA: 0x5844880
        private void StackOnAmountChanged(IInventoryStack stack, int oldamount, int newamount)
        {
            _quickContainer.CountLabel.text = stack.GetAmount().ToString();
        }

        // PORTED_RVA: 0x5844280
        private void UpdateButton()
        {
            bool isEmpty = _equipInventoryCell.IsEmpty();
            _quickContainer.Root.SetSafeActive(!isEmpty);
            if (isEmpty)
            {
                return;
            }

            IInventoryStack stack = _equipInventoryCell.Stack;
            InventoryStackView view = Context.References.InventoryStackViews[stack.Id];
            _quickContainer.Icon.sprite = _battleController.Manager.LoadManager.GetSprite(view.Sprite);
            _quickContainer.CountLabel.text = stack.DefaultMaxAmount() == 1
                ? string.Empty
                : stack.GetAmount().ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x5844964
        protected override void OnDispose()
        {
            if (_equipInventoryCell == null)
            {
                return;
            }

            if (!_equipInventoryCell.IsEmpty())
            {
                _equipInventoryCell.Stack.AmountChanged -= StackOnAmountChanged;
            }

            _equipInventoryCell.StackAdded -= EquipInventoryCellOnStackAdded;
            _equipInventoryCell.StackRemoved -= EquipInventoryCellOnStackRemoved;
        }
    }
}
