// PORTED_CLASS: Assets.Core.Manager.ModelViews.ActiveTransportModuleButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class ActiveTransportModuleButtonStateController : ButtonStateController<ButtonModelState>
    {
        private readonly TransportModuleContainer _container;
        private readonly CharacterModel _characterModel;
        private IInventoryCell _moduleCell;
        [CanBeNull]
        private IDurabilityInventoryStack _durabilityStack;

        // PORTED_RVA: 0x5833784
        public ActiveTransportModuleButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _container = (TransportModuleContainer)container;
            _characterModel = (CharacterModel)locationObject;
        }

        // PORTED_RVA: 0x58338e4
        protected override void OnInit()
        {
            _container.Root.SetSafeActive(true);
            _container.LockState.State = 0;
            _characterModel.Transport.ModuleBox.TryGetByTag("active_module", out _moduleCell);
            _durabilityStack = _moduleCell.Stack as IDurabilityInventoryStack;
            DrawIcon();
            UpdateDurability();
            Attach();
        }

        // PORTED_RVA: 0x5833a5c
        private void DrawIcon()
        {
            var stackView = Context.References.InventoryStackViews[_moduleCell.Stack.Id];
            _container.Image.sprite = _battleController.Manager.LoadManager.GetSprite(stackView.Sprite);
        }

        // PORTED_RVA: 0x5833bfc
        private void UpdateDurability()
        {
            if (_durabilityStack == null)
            {
                return;
            }

            _container.DurabilitySprite.fillAmount = (float)_durabilityStack.Durability / _durabilityStack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x5833d48
        private void Attach()
        {
            if (_durabilityStack == null)
            {
                return;
            }

            _durabilityStack.DurabilityChanged += OnDurabilityChanged;
        }

        // PORTED_RVA: 0x5833e44
        private void Detach()
        {
            if (_durabilityStack == null)
            {
                return;
            }

            _durabilityStack.DurabilityChanged -= OnDurabilityChanged;
        }

        // PORTED_RVA: 0x5833f44
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5833ff0
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x583407c
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x5834080
        private void OnDurabilityChanged(IDurabilityInventoryStack _, int __, int ___)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x5834084
        protected override void OnDispose()
        {
            Detach();
        }
    }
}
