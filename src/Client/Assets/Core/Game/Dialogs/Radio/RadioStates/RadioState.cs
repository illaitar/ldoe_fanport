// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public abstract class RadioState
    {
        public const string ContentStateDefault = "event-off";
        public const string ContentStateEvent = "event-on";

        protected bool _isAvailable;
        protected bool _isConfirmButtonAvailable;
        protected GameManager _manager;
        protected Arguments _arguments;
        protected RadioStateViewDescription _viewDescription;
        protected IActionDescription _action;
        protected RadioDialogContainer _radioDialogContainer;
        private string _key;
        private IRequirement _confirmButtonRequirement;
        private RadioStateMarker _marker;
        private RadioStateQuestButton _questButton;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4ecd6ec
        // PORTED_RVA: 0x4ece9fc
        public event Action<string> QuestButtonClicked = delegate { };

        // PORTED_RVA: 0x4ecd79c
        // PORTED_RVA: 0x4eceaac
        public event Action CloseRequested = delegate { };

        // PORTED_RVA: 0x4ece4d0
        public float MarkerPosition => _marker.MarkerPosition;

        // PORTED_RVA: 0x4ed4ae4
        public bool IsConfirmButtonAvailable => _isConfirmButtonAvailable;

        // PORTED_RVA: 0x4ed4aec
        public bool IsAvailable => _isAvailable;

        // PORTED_RVA: 0x4ed4af4
        public virtual string ContentStateName => ContentStateDefault;

        // PORTED_RVA: 0x4ed37f4
        public virtual void Init(string key, GameManager manager, Arguments arguments, RadioStateViewDescription viewDescription, RadioDialogContainer container)
        {
            _key = key;
            _arguments = arguments;
            _manager = manager;
            _viewDescription = viewDescription;
            _manager.References.Actions.TryGetValue(_viewDescription.ActionId, out _action);
            _radioDialogContainer = container;
            _confirmButtonRequirement = _manager.References.Requirements[_viewDescription.ButtonShowRequirementId].Requirement;
            _marker = new RadioStateMarker(_key, _radioDialogContainer.MarkersRootTransform, manager, _viewDescription);
            _questButton = new RadioStateQuestButton(_key, _radioDialogContainer.QuestsRootTransform, manager, _arguments, _viewDescription, OnQuestButtonClicked);
            Refresh();
        }

        // PORTED_RVA: 0x4ed4f78
        private void OnQuestButtonClicked()
        {
            QuestButtonClicked(_key);
        }

        // PORTED_RVA: 0x4ed43fc
        protected void RequestClose()
        {
            CloseRequested();
        }

        // PORTED_RVA: 0x4ed4f9c
        public virtual void Tick()
        {
        }

        // PORTED_RVA: 0x4ece340
        public void TickQuestButton()
        {
            _questButton.Tick();
        }

        // PORTED_RVA: 0x4ed27d0
        protected void UpdateMarker(bool needShow)
        {
            _marker.SetVisible(_isAvailable && needShow);
        }

        // PORTED_RVA: 0x4ed2c98
        public virtual void Refresh()
        {
            _isAvailable = _action.Check(_manager.Player, _arguments);
            _questButton.SetVisible(_isAvailable);
            if (!_isAvailable)
            {
                _marker.SetVisible(false);
            }
        }

        // PORTED_RVA: 0x4ed4fd0
        public virtual bool Check(float value)
        {
            if (!_isAvailable)
            {
                return false;
            }

            return Math.Abs(value - _marker.MarkerPosition) < 0.0125f;
        }

        // PORTED_RVA: 0x4ed26fc
        public virtual void Set()
        {
            _questButton.SetSelection(true);
            _radioDialogContainer.RadioDialogMessages.Show(_viewDescription);
            RefreshConfirmButtonState();
            if (_isConfirmButtonAvailable)
            {
                _radioDialogContainer.ConfirmButton.Button.onClick.AddListener(OnConfirmClick);
            }
        }

        // PORTED_RVA: 0x4ed2a00
        protected void RefreshConfirmButtonState()
        {
            _isConfirmButtonAvailable = _confirmButtonRequirement.Check(_manager.Player);
            _radioDialogContainer.ConfirmButton.Root.SetSafeActive(_isConfirmButtonAvailable);
        }

        // PORTED_RVA: 0x4ed508c
        protected virtual void OnConfirmClick()
        {
        }

        // PORTED_RVA: 0x4ed4018
        public virtual void Unset()
        {
            _questButton.SetSelection(false);
            StopSound();
            _radioDialogContainer.ConfirmButton.Button.onClick.RemoveListener(OnConfirmClick);
            Refresh();
        }

        // PORTED_RVA: 0x4ed4a60
        public virtual void Dispose()
        {
        }

        // PORTED_RVA: 0x4ed2800
        protected void PlaySound()
        {
            _sound = _manager.SoundManager.PlaySound("sounds/other/radio_contact");
        }

        // PORTED_RVA: 0x4ed5090
        private void StopSound()
        {
            if (_sound != null)
            {
                _sound.Stop();
                _sound = null;
            }
        }

        // PORTED_RVA: 0x4ed2ae8
        protected RadioState()
        {
        }
    }
}
