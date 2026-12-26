// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.BaseMercenaryPerkButtonStateController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public abstract class BaseMercenaryPerkButtonStateController : ButtonStateController<ButtonModelState>
    {
        protected readonly MercenaryPerkContainer _perkContainer;
        protected readonly CharacterModel _mercenaryCharacterModel;
        protected readonly NewMercenaryDescription _mercenaryDescription;
        protected BaseMercenaryPerkDescription _basePerkDescription;
        protected MercenaryPerkState _state;
        protected readonly int _glowingTrigger;
        protected readonly int _hideTrigger;
        protected readonly int _immediatelyActivateTrigger;
        protected readonly int _immediatelyDeactivateTrigger;
        protected readonly int _deadTrigger;
        protected readonly int _revivalTrigger;

        // PORTED_RVA: 0x4cf4c90
        protected BaseMercenaryPerkButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _perkContainer = (MercenaryPerkContainer)Container;
            _mercenaryCharacterModel = (CharacterModel)locationObject;
            _mercenaryDescription = GetMercenaryDescriptionByCharacter(_mercenaryCharacterModel).AsRight;
            _state = MercenaryPerkState.NotInitialized;
            _glowingTrigger = Animator.StringToHash(_perkContainer.GlowingTrigger);
            _hideTrigger = Animator.StringToHash(_perkContainer.HideTrigger);
            _immediatelyActivateTrigger = Animator.StringToHash(_perkContainer.ImmediatelyActivateTrigger);
            _immediatelyDeactivateTrigger = Animator.StringToHash(_perkContainer.ImmediatelyDeactivateTrigger);
            _deadTrigger = Animator.StringToHash(_perkContainer.DeadTrigger);
            _revivalTrigger = Animator.StringToHash(_perkContainer.RevivalTrigger);

            IDictionary<string, object> perkNode = Context.References.ContentViews["mercenaries_perks"].ParamsNode.TryGetNode(_mercenaryDescription.Id);
            string type = perkNode.GetString("type", string.Empty);
            _basePerkDescription = FactoryManager.Factory.Build<BaseMercenaryPerkDescription>(type, _mercenaryDescription.Id, perkNode);
            Attach();
        }

        // PORTED_RVA: 0x4cf535c
        private void Attach()
        {
            _mercenaryCharacterModel.Stats["health"].AmountChanged += OnTrackingResourceChanged;
            _battleController.Location.TriggerChanged += OnLocationTriggerChanged;
            foreach (string resourceId in _basePerkDescription.TrackingResourceIds)
            {
                Context.Player.Resources.Get<IResource>(resourceId).AmountChanged += OnTrackingResourceChanged;
            }
            foreach (string resourceId in _basePerkDescription.TrackingLocationResourceIds)
            {
                Context.LocationModel.Resources.Get<IResource>(resourceId).AmountChanged += OnTrackingResourceChanged;
            }
        }

        // PORTED_RVA: 0x4cf5974
        private void Detach()
        {
            _mercenaryCharacterModel.Stats["health"].AmountChanged -= OnTrackingResourceChanged;
            _battleController.Location.TriggerChanged -= OnLocationTriggerChanged;
            foreach (string resourceId in _basePerkDescription.TrackingResourceIds)
            {
                Context.Player.Resources.Get<IResource>(resourceId).AmountChanged -= OnTrackingResourceChanged;
            }
            foreach (string resourceId in _basePerkDescription.TrackingLocationResourceIds)
            {
                Context.LocationModel.Resources.Get<IResource>(resourceId).AmountChanged -= OnTrackingResourceChanged;
            }
        }

        // PORTED_RVA: 0x4cf5f98
        private void OnTrackingResourceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4cf6034
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (_basePerkDescription.TrackingTriggerIds.Contains(triggerId))
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x4cf5f9c
        protected void UpdateView()
        {
            MercenaryPerkState state = CalcState();
            if (state != _state)
            {
                MercenaryPerkState oldState = _state;
                _state = state;
                OnStateChanged(oldState, state);
            }

            UpdateCurrentState();
        }

        // PORTED_RVA: 0x4cf62a8
        private void UpdateCurrentState()
        {
            switch (_state)
            {
                case MercenaryPerkState.NotActive:
                    UpdateNotActiveView();
                    break;
                case MercenaryPerkState.Active:
                    UpdateActiveView();
                    break;
                case MercenaryPerkState.Knock:
                    UpdateKnockView();
                    break;
            }
        }

        // PORTED_RVA: 0x4cf6300
        protected void UpdateIcons()
        {
            if (_basePerkDescription == null)
            {
                return;
            }

            _perkContainer.MercenaryIcon.sprite = _battleController.Manager.LoadManager.GetSprite(_mercenaryDescription.Icon);
            string perkSpriteId = _basePerkDescription.PerkSpriteIdLabel.GetLabel(_mercenaryCharacterModel, Context.StandardArguments);
            _perkContainer.PerkIcon.sprite = _battleController.Manager.LoadManager.GetSprite(perkSpriteId);
        }

        // PORTED_RVA: 0x4cf6478
        protected void UpdateProgressBar(float progress)
        {
            float fillAmount = progress >= 1f
                ? _perkContainer.MaxProgressBarAmount
                : _perkContainer.MaxProgressBarAmount * progress;
            _perkContainer.Cooldown.fillAmount = Mathf.Clamp01(fillAmount);
        }

        // PORTED_RVA: 0x4cf64bc
        protected void UpdateProgressBarColor()
        {
            _perkContainer.ProgressBarColorState.State = (int)_basePerkDescription.ProgressBarColorNumber.Generate(_mercenaryCharacterModel, Context.StandardArguments);
        }

        // PORTED_RVA: 0x4cf65c4
        protected void ResetAllTriggers()
        {
            Container.Animator.ResetTrigger(_immediatelyActivateTrigger);
            Container.Animator.ResetTrigger(_immediatelyDeactivateTrigger);
            Container.Animator.ResetTrigger(_glowingTrigger);
            Container.Animator.ResetTrigger(_hideTrigger);
            Container.Animator.ResetTrigger(_deadTrigger);
            Container.Animator.ResetTrigger(_revivalTrigger);
        }

        // PORTED_RVA: 0x4cf66a4
        protected bool CheckAvailable()
        {
            return _basePerkDescription.CheckAvailable.Check(_mercenaryCharacterModel, Context.StandardArguments);
        }

        // PORTED_RVA: 0x4cf5104
        private IEither<bool, NewMercenaryDescription> GetMercenaryDescriptionByCharacter(CharacterModel character)
        {
            foreach (KeyValuePair<string, NewMercenaryDescription> pair in Context.References.NewMercenariesDescription.Mercenaries)
            {
                if (character.AvatarDescription.Tags.Contains(pair.Key))
                {
                    return new Right<bool, NewMercenaryDescription>(pair.Value);
                }
            }

            return new Left<bool, NewMercenaryDescription>(false);
        }

        // PORTED_RVA: 0x4cf60ac
        protected MercenaryPerkState CalcState()
        {
            if (_mercenaryCharacterModel.Stats["health"].GetAmount() <= 1.0)
            {
                return MercenaryPerkState.Knock;
            }

            return _basePerkDescription.CheckActive.Check(_mercenaryCharacterModel, Context.StandardArguments)
                ? MercenaryPerkState.Active
                : MercenaryPerkState.NotActive;
        }

        // PORTED_RVA: 0x4cf676c
        protected override void OnDispose()
        {
            Detach();
        }

        protected abstract void UpdateNotActiveView();
        protected abstract void UpdateActiveView();
        protected abstract void UpdateKnockView();
        protected abstract void OnStateChanged(MercenaryPerkState oldState, MercenaryPerkState newState);
    }
}
