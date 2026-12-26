// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.ReputationTaskCounterViewLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class ReputationTaskCounterViewLogic : QuestTaskViewLogicBase<ReputationTaskCounterViewLogicDescription, ITaskCounterViewLogicContainer>
    {
        private IExperienceResource _reputationResource;
        private int _endLevel;

        // PORTED_RVA: 0x5c75bcc
        public ReputationTaskCounterViewLogic(GameManager manager, ITask task, ITaskViewDescription taskDescription, ReputationTaskCounterViewLogicDescription logicDescription, ITaskCounterViewLogicContainer container)
            : base(manager, task, taskDescription, logicDescription, container)
        {
        }

        // PORTED_RVA: 0x5c75c54
        public override void OnInit()
        {
            _reputationResource = _manager.Player.Resources.Get<IExperienceResource>(_logicDescription.ReputationResourceId);
            if (_reputationResource == null || !(_taskDescription is ReputationTaskDescription repDescription))
            {
                return;
            }

            _endLevel = repDescription.EndLevel;
            _reputationResource.OnExperienceAmountChanged += OnExperienceChanged;
            _reputationResource.LevelChanged += OnReputationLevelChanged;
            UpdateDisplay();
            SetVisibilityState(Type, _task.State != TaskState.Paused);
        }

        // PORTED_RVA: 0x5c76314
        protected override void OnDispose()
        {
            if (_reputationResource == null)
            {
                return;
            }
            _reputationResource.OnExperienceAmountChanged -= OnExperienceChanged;
            _reputationResource.LevelChanged -= OnReputationLevelChanged;
        }

        // PORTED_RVA: 0x5c764d0
        private void OnExperienceChanged(double oldValue, double newValue, double overdraft)
        {
            UpdateDisplay();
        }

        // PORTED_RVA: 0x5c764d4
        private void OnReputationLevelChanged(IResource resource, int oldLevel, int newLevel)
        {
            UpdateDisplay();
        }

        // PORTED_RVA: 0x5c75fd0
        private void UpdateDisplay()
        {
            if (_reputationResource == null)
            {
                return;
            }

            int currentLevelIndex = _reputationResource.CurrentLevelIndex;
            if (_endLevel < 1 || currentLevelIndex < _endLevel)
            {
                var (_, current, total, _) = _reputationResource.GetExperienceProgressToNextLevel(currentLevelIndex);
                _container.SetCounterValueText(string.Format("{0}/{1}", (int)current, (int)total));
            }
            else
            {
                var (_, _, total, _) = _reputationResource.GetExperienceProgressToNextLevel(_endLevel - 1);
                _container.SetCounterValueText(string.Format("{0}/{1}", total, total));
            }
        }

        // PORTED_RVA: 0x5c764d8
        protected override void OnVisibilityChange(bool isVisible)
        {
            _container.TriggerPauseReasonVisibility(!isVisible);
            _container.TriggerTaskCounterVisibility(isVisible);
        }

        // PORTED_RVA: 0x5c765f8
        protected override void OnUpdate()
        {
        }
    }
}
