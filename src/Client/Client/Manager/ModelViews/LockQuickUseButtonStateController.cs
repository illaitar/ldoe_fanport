// PORTED_CLASS: Client.Manager.ModelViews.LockQuickUseButtonStateController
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
    public class LockQuickUseButtonStateController : ButtonStateController<LockQuickUseButtonModelState>
    {
        private readonly QuickButtonContainer _container;
        private readonly CharacterModel _characterModel;
        private bool _messageShown;
        private double _hideMessageTs;

        // PORTED_RVA: 0x4ea7e94
        public LockQuickUseButtonStateController(
            LockQuickUseButtonModelState state,
            PushButtonContainer container,
            BattleContext context,
            ILocationObject locationObject,
            BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _container = (QuickButtonContainer)Container;
            _characterModel = (CharacterModel)locationObject;
        }

        // PORTED_RVA: 0x4ea8004
        protected override void OnInit()
        {
            IInventoryStack stack = _characterModel.TaggedEquip[State.SlotTag]?.Stack;
            if (stack == null)
            {
                return;
            }

            _container.Root.SetSafeActive(true);
            _container.LockState.State = 1;
            InventoryStackView stackView = Context.References.InventoryStackViews[stack.Id];
            _container.Icon.sprite = _battleController.Manager.LoadManager.GetSprite(stackView.Sprite);
        }

        // PORTED_RVA: 0x4ea81b8
        protected override void OnPush()
        {
            if (!_messageShown)
            {
                ShowMessage();
                _hideMessageTs = Context.TsNow.Now + State.MessageTime;
            }

            _container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4ea84dc
        protected override void OnUp()
        {
            _container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x4ea8544
        protected override void OnUpdate()
        {
            if (_messageShown && Context.TsNow.Now >= _hideMessageTs)
            {
                HideMessage();
            }
        }

        // PORTED_RVA: 0x4ea8308
        private void ShowMessage()
        {
            if (_container.LockTipGo == null)
            {
                return;
            }

            _messageShown = true;
            _container.LockTipText.text = LocalizationManager.GetTermTranslation(State.MessageTerm.GetLabel(_characterModel, _characterModel.Context.Arguments));
            _container.LockTipGo.SetActive(true);
        }

        // PORTED_RVA: 0x4ea8614
        private void HideMessage()
        {
            if (_container.LockTipGo == null)
            {
                return;
            }

            _messageShown = false;
            _container.LockTipGo.SetActive(false);
        }

        // PORTED_RVA: 0x4ea86b0
        protected override void OnDispose()
        {
            _container.LockState.State = 0;
            HideMessage();
        }
    }
}
