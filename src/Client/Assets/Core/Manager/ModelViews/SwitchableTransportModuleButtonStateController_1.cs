// PORTED_CLASS: Assets.Core.Manager.ModelViews.SwitchableTransportModuleButtonStateController`1
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;
using Client.Manager.ModelViews;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    internal class SwitchableTransportModuleButtonStateController<TModelState> : ButtonStateController<TModelState>
        where TModelState : SwitchableTransportModuleButtonModelState
    {
        protected readonly TransportModuleContainer _container;
        protected readonly CharacterModel _character;
        protected readonly TModelState _state;
        private IDurabilityInventoryStack _stack;

        // PORTED_RVA: 0x7b9a74c
        public SwitchableTransportModuleButtonStateController(TModelState state, PushButtonContainer container, BattleContext context, ILocationObject character, BattleController battleController)
            : base(state, container, context, character, battleController)
        {
            _container = (TransportModuleContainer)container;
            _character = (CharacterModel)character;
            _state = state;
        }

        // PORTED_RVA: 0x7b9a8b8
        protected override void OnInit()
        {
            _container.Root.SetSafeActive(true);
            _container.LockState.State = State.StateIndex;
            if (_character.Transport.ModuleBox.TryGetByStackId(_state.StackId, out IInventoryStack stack))
            {
                _stack = stack as IDurabilityInventoryStack;
                _stack.DurabilityChanged += OnDurabilityChanged;
            }

            DrawIcon();
            UpdateDurability();
        }

        // PORTED_RVA: 0x7b9aa64
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x7b9aaf0
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x7b9ab5c
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x7b9ab60
        private void DrawIcon()
        {
            InventoryStackView stackView = Context.References.InventoryStackViews[_stack.Id];
            _container.Image.sprite = _battleController.Manager.LoadManager.GetSprite(stackView.Sprite);
        }

        // PORTED_RVA: 0x7b9ac88
        private void OnDurabilityChanged(IDurabilityInventoryStack _, int __, int ___)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x7b9ac8c
        private void UpdateDurability()
        {
            if (_stack == null)
            {
                return;
            }

            _container.DurabilitySprite.fillAmount = (float)_stack.Durability / _stack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x7b9add8
        protected override void OnDispose()
        {
            if (_stack == null)
            {
                return;
            }

            _stack.DurabilityChanged -= OnDurabilityChanged;
        }
    }
}
