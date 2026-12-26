// PORTED_CLASS: Client.Models.Users.EventModel.SimpleAvailabilityObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.GlobalTimers;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Models.Model.GlobalTimers;

namespace Client.Models.Users.EventModel
{
    public sealed class SimpleAvailabilityObserver : IAvailabilityObserver
    {
        private bool? _currentState;
        private readonly Player _player;
        private readonly SimpleAvailabilityProviderDescription _description;
        private readonly GlobalTimersModelView _globalTimersModelView;
        private readonly string _globalTimerId;
        private readonly IGlobalTimer _globalTimer;
        private readonly IRequirementObserver _customRequirementObserver;

        // PORTED_RVA: 0x4a27014
        // PORTED_RVA: 0x4a270c4
        public event Action<IAvailabilityObserver> GlobalTimerCompleted;

        // PORTED_RVA: 0x4a27174
        // PORTED_RVA: 0x4a27224
        public event Action<IAvailabilityObserver> Completed;

        // PORTED_RVA: 0x4a272d4
        // PORTED_RVA: 0x4a27384
        public event Action<IAvailabilityObserver> Incompleted;

        // PORTED_RVA: 0x4a27434
        // PORTED_RVA: 0x4a2743c
        public bool Attached { get; private set; }

        // PORTED_RVA: 0x4a20f18
        public SimpleAvailabilityObserver(string globalTimerId, Player player, SimpleAvailabilityProviderDescription description)
        {
            _player = player;
            _description = description;
            _globalTimersModelView = player.Context.GlobalTimersModelView;
            _globalTimerId = globalTimerId;
            _globalTimer = description.GlobalTimer != null ? _globalTimersModelView.GlobalTimers[globalTimerId] : null;
            _customRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(description.CustomRequirement.Type, new object[] { player, description.CustomRequirement });
        }

        // PORTED_RVA: 0x4a27444
        public void Attach()
        {
            if (Attached)
            {
                return;
            }
            if (_globalTimer != null)
            {
                _globalTimersModelView.AddActivationCallback(_globalTimerId, UpdateState);
                _globalTimersModelView.AddCompletionCallback(_globalTimerId, CallGlobalTimerCompleted);
            }
            if (_description.TutorCompletionRequired)
            {
                _player.BoolFlags[_description.TutorBoolFlag].Changed += OnBoolFlagChanged;
            }
            if (_description.TutorCompletionRequired || !string.IsNullOrEmpty(_description.CustomCompletionQuest))
            {
                _player.QuestsCollection.QuestCompleted += OnQuestCompleted;
                if (!string.IsNullOrEmpty(_description.CustomCompletionTask))
                {
                    _player.QuestsCollection.TaskCompleted += OnTaskCompleted;
                }
            }
            if (_description.PlayerLevelRequired.HasValue)
            {
                ((ExperienceResource)_player.Resources[_description.PlayerLevelResource]).LevelChanged += OnPlayerLevelChanged;
            }
            _customRequirementObserver.Attach();
            _customRequirementObserver.Completed += OnRequirementObserverChanged;
            _customRequirementObserver.Incompleted += OnRequirementObserverChanged;
            _customRequirementObserver.Changed += OnRequirementObserverChanged;
            Attached = true;
        }

        // PORTED_RVA: 0x4a27a6c
        public void Detach()
        {
            if (!Attached)
            {
                return;
            }
            if (_globalTimer != null)
            {
                _globalTimersModelView.RemoveActivationCallback(_globalTimerId, UpdateState);
                _globalTimersModelView.RemoveCompletionCallback(_globalTimerId, CallGlobalTimerCompleted);
            }
            if (_description.TutorCompletionRequired)
            {
                _player.BoolFlags[_description.TutorBoolFlag].Changed -= OnBoolFlagChanged;
            }
            if (_description.TutorCompletionRequired || !string.IsNullOrEmpty(_description.CustomCompletionQuest))
            {
                _player.QuestsCollection.QuestCompleted -= OnQuestCompleted;
                if (!string.IsNullOrEmpty(_description.CustomCompletionTask))
                {
                    _player.QuestsCollection.TaskCompleted -= OnTaskCompleted;
                }
            }
            if (_description.PlayerLevelRequired.HasValue)
            {
                ((ExperienceResource)_player.Resources[_description.PlayerLevelResource]).LevelChanged -= OnPlayerLevelChanged;
            }
            _customRequirementObserver.Completed -= OnRequirementObserverChanged;
            _customRequirementObserver.Incompleted -= OnRequirementObserverChanged;
            _customRequirementObserver.Changed -= OnRequirementObserverChanged;
            _customRequirementObserver.Detach();
            _currentState = null;
            Attached = false;
        }

        // PORTED_RVA: 0x4a28098
        public bool Check()
        {
            bool globalTimerOk = _globalTimer == null || _globalTimer.GetActivityInfo().Item1;
            bool tutorOk = !_description.TutorCompletionRequired || _player.QuestsCollection.IsQuestComplete(_description.TutorQuest) || _player.BoolFlags[_description.TutorBoolFlag].IsActive;
            bool customQuestOk = !_player.QuestsCollection.ActiveQuests.ContainsKey(_description.CustomCompletionQuest) || (string.IsNullOrEmpty(_description.CustomCompletionTask)
                ? _player.QuestsCollection.ActiveQuests[_description.CustomCompletionQuest].State == QuestNodeState.Completed
                : _player.QuestsCollection.ActiveQuests[_description.CustomCompletionQuest].Tasks[_description.CustomCompletionTask].State == TaskState.Completed);
            bool playerLevelOk = !_description.PlayerLevelRequired.HasValue || GetPlayerLevel() >= _description.PlayerLevelRequired.Value;
            return _description.CustomRequirement.Check(_player, _player.Context.Arguments) && globalTimerOk && tutorOk && customQuestOk && playerLevelOk;

            // PORTED_RVA: 0x4a286b8
            int GetPlayerLevel()
            {
                return ((ExperienceResource)_player.Resources[_description.PlayerLevelResource]).CurrentLevelIndex + 1;
            }
        }

        // PORTED_RVA: 0x4a287dc
        private void OnQuestCompleted(string quest)
        {
            if (quest == _description.TutorQuest || quest == _description.CustomCompletionQuest)
            {
                UpdateState();
            }
        }

        // PORTED_RVA: 0x4a2890c
        private void OnTaskCompleted(string questId, string taskId)
        {
            if (questId == _description.CustomCompletionQuest && taskId == _description.CustomCompletionTask)
            {
                UpdateState();
            }
        }

        // PORTED_RVA: 0x4a28978
        private void OnBoolFlagChanged()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4a2897c
        private void OnPlayerLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4a28980
        private void OnRequirementObserverChanged(IRequirementObserver observer)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4a28844
        private void UpdateState()
        {
            bool state = Check();
            if (!_currentState.HasValue || _currentState.Value != state)
            {
                _currentState = state;
                if (state)
                {
                    CallCompleted();
                }
                else
                {
                    CallIncompleted();
                }
            }
        }

        // PORTED_RVA: 0x4a289c4
        private void CallGlobalTimerCompleted()
        {
            GlobalTimerCompleted?.Invoke(this);
        }

        // PORTED_RVA: 0x4a28984
        private void CallCompleted()
        {
            Completed?.Invoke(this);
        }

        // PORTED_RVA: 0x4a289a4
        private void CallIncompleted()
        {
            Incompleted?.Invoke(this);
        }
    }
}
