// PORTED_CLASS: Client.Manager.ModelViews.LockTransportModuleButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Client.Manager.ModelViews
{
    public class LockTransportModuleButtonStateController : ButtonStateController<LockTransportModuleButtonModelState>
    {
        private readonly TransportModuleContainer _container;
        private readonly CharacterModel _characterModel;
        private IDurabilityInventoryStack _stack;
        private bool _messageShown;
        private double _hideMessageTs;

        // PORTED_RVA: 0x4ea8708
        public LockTransportModuleButtonStateController(
            LockTransportModuleButtonModelState state,
            PushButtonContainer container,
            BattleContext context,
            ILocationObject locationObject,
            BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _container = (TransportModuleContainer)container;
            _characterModel = (CharacterModel)locationObject;
        }

        // PORTED_RVA: 0x4ea8868
        protected override void OnInit()
        {
            if (_characterModel.Transport == null)
            {
                return;
            }

            if (!_characterModel.Transport.ModuleBox.TryGetByStackId(State.StackId, out IInventoryStack stack))
            {
                return;
            }

            _container.Root.SetSafeActive(true);
            _container.LockState.State = State.StateIndex;
            InventoryStackView stackView = Context.References.InventoryStackViews[stack.Id];
            _container.Image.sprite = _battleController.Manager.LoadManager.GetSprite(stackView.Sprite);
            _stack = stack as IDurabilityInventoryStack;
            if (_stack != null)
            {
                _stack.DurabilityChanged += OnDurabilityChanged;
            }

            UpdateDurability();
        }

        // PORTED_RVA: 0x4ea8cac
        private void OnDurabilityChanged(IDurabilityInventoryStack _, int __, int ___)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x4ea8b14
        private void UpdateDurability()
        {
            if (_stack == null || _container.DurabilitySprite == null)
            {
                return;
            }

            _container.DurabilitySprite.fillAmount = (float)_stack.Durability / _stack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x4ea8cb0
        protected override void OnPush()
        {
            if (!_messageShown)
            {
                ShowMessage();
                _hideMessageTs = Context.TsNow.Now + State.MessageTime;
            }

            _container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4ea8f7c
        protected override void OnUp()
        {
            _container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x4ea8fe4
        protected override void OnUpdate()
        {
            if (_messageShown && Context.TsNow.Now >= _hideMessageTs)
            {
                HideMessage();
            }
        }

        // PORTED_RVA: 0x4ea8e00
        private void ShowMessage()
        {
            _messageShown = true;
            _container.LockTipText.text = LocalizationManager.GetTermTranslation(State.MessageTerm.GetLabel(_characterModel, _characterModel.Context.Arguments));
            _container.LockTipGo.SetActive(true);
        }

        // PORTED_RVA: 0x4ea90b4
        private void HideMessage()
        {
            _messageShown = false;
            _container.LockTipGo.SetActive(false);
        }

        // PORTED_RVA: 0x4ea90e0
        protected override void OnDispose()
        {
            HideMessage();
            if (_stack != null)
            {
                _stack.DurabilityChanged -= OnDurabilityChanged;
            }
        }
    }
}
