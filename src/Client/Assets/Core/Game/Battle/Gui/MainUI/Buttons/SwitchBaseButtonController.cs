// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SwitchBaseButtonController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Core.Models.Typed;
using Extensions;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SwitchBaseButtonController : UiSwithButtonController
    {
        private readonly string _dialogId = "switch_base_dialog";
        private readonly string _animationTriggerOn = "Show";
        private readonly string _animationTriggerOff = "Hide";
        private SwitchBaseButtonContainer _switchBaseButtonContainer;
        private ContentView _contentView;
        private IRequirement _dialogRequirement;
        private IReward _dialogReward;
        private IRequirementObserver _requirementObserver;

        // PORTED_RVA: 0x4d0af30
        public override string KeyId => "switch_base_button";

        // PORTED_RVA: 0x4d0af70
        protected override void OnInit()
        {
            _switchBaseButtonContainer = Container as SwitchBaseButtonContainer;
            _contentView = Manager.References.ContentViews[_dialogId];

            IDictionary<string, object> showRequirementNode = _contentView.ParamsNode.TryGetNode("show_requirement");
            _dialogRequirement = FactoryManager.Factory.Build<IRequirement>(
                showRequirementNode.GetString("type", string.Empty),
                new object[] { showRequirementNode });

            IDictionary<string, object> confirmRewardNode = _contentView.ParamsNode.TryGetNode("confirm_reward");
            _dialogReward = FactoryManager.Factory.Build<IReward>(
                confirmRewardNode.GetString("type", string.Empty),
                new object[] { confirmRewardNode });

            if (_buttonViewModel.CurrentState?.Item is SwitchBaseButtonModelState modelState)
            {
                DrawCurrentStateIcon(modelState);
                _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                    ((ITyped)modelState.AnimationRequirement).Type,
                    new object[] { Manager.Player, modelState.AnimationRequirement });
                _requirementObserver.Attach();
                _requirementObserver.Changed += OnAnimationRequirementChanged;
                SetAnimation(_requirementObserver.Check());
            }
        }

        // PORTED_RVA: 0x4d0b860
        protected override void OnSetButtonEnable(bool state)
        {
            if (_buttonViewModel.CurrentState?.Item is SwitchBaseButtonModelState modelState)
            {
                DrawCurrentStateIcon(modelState);
            }

            if (_requirementObserver != null)
            {
                SetAnimation(_requirementObserver.Check());
            }
        }

        // PORTED_RVA: 0x4d0b9f8
        private void OnAnimationRequirementChanged(IRequirementObserver observer)
        {
            SetAnimation(_requirementObserver.Check());
        }

        // PORTED_RVA: 0x4d0b6e8
        private void DrawCurrentStateIcon(SwitchBaseButtonModelState modelState)
        {
            Container.PerkIcon.sprite = Manager.LoadManager.GetSprite(modelState.IconId);
            SetAnimation(modelState.AnimationRequirement.Check(Manager.Player, Manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x4d0baac
        protected override void OnDown(PointerEventData eventData)
        {
            if (!_dialogRequirement.Check(Manager.Player))
            {
                base.OnDown(eventData);
                return;
            }

            YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup(_dialogId);
            dialog.AddOnConfirm(OnDialogConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4d0bc44
        private void OnDialogConfirmed(bool confirmed)
        {
            if (!confirmed)
            {
                return;
            }

            _dialogReward.Award(Manager.Player);
            _buttonViewModel.CallDown();
        }

        // PORTED_RVA: 0x4d0b824
        private void SetAnimation(bool isActive)
        {
            Container.Animator.SetTrigger(isActive ? _animationTriggerOn : _animationTriggerOff);
        }

        // PORTED_RVA: 0x4d0bd90
        protected override void OnDispose()
        {
            if (_requirementObserver == null)
            {
                return;
            }

            _requirementObserver.Detach();
            _requirementObserver.Changed -= OnAnimationRequirementChanged;
            _requirementObserver = null;
        }

        // PORTED_RVA: 0x4d0bf18
        public SwitchBaseButtonController()
        {
        }
    }
}
