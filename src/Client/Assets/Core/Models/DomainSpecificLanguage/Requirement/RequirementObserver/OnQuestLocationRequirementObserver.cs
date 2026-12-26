// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.OnQuestLocationRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class OnQuestLocationRequirementObserver : RequirementObserver<OnQuestLocationRequirement>
    {
        private readonly QuestsCollection _quests;
        private readonly string _questId;

        // PORTED_RVA: 0x47b7154
        public OnQuestLocationRequirementObserver(IEntity entity, OnQuestLocationRequirement requirement)
            : base(entity, requirement)
        {
            _quests = entity.Context.Player.QuestsCollection;
            _questId = requirement.Quest;
        }

        // PORTED_RVA: 0x47b725c
        protected override void OnAttach()
        {
            _quests.AddEvent += OnQuestAdded;
            _quests.QuestCompleted += OnQuestChanged;
            _quests.CancelEvent += OnQuestCancel;
            _quests.TaskStateChanged += OnQuestTaskChanged;
            _entity.Context.Player.GlobalMapMovement.Changed += OnGlobalMapMovementChanged;
        }

        // PORTED_RVA: 0x47b74e0
        private void OnQuestCancel(IQuest questInfo)
        {
            if (questInfo.Id == _questId)
            {
                UpdateCompletedState();
            }
        }

        // PORTED_RVA: 0x47b75fc
        private void OnQuestAdded(IQuestInfo questInfo)
        {
            OnQuestChanged(questInfo.Id);
        }

        // PORTED_RVA: 0x47b76a8
        private void OnQuestTaskChanged(string questId, string taskId)
        {
            OnQuestChanged(questId);
        }

        // PORTED_RVA: 0x47b7590
        private void OnQuestChanged(string questId)
        {
            if (questId == _questId)
            {
                UpdateCompletedState();
            }
        }

        // PORTED_RVA: 0x47b76ac
        private void OnGlobalMapMovementChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b76f4
        protected override void OnDetach()
        {
            _quests.AddEvent -= OnQuestAdded;
            _quests.QuestCompleted -= OnQuestChanged;
            _quests.CancelEvent -= OnQuestCancel;
            _quests.TaskStateChanged -= OnQuestTaskChanged;
            _entity.Context.Player.GlobalMapMovement.Changed -= OnGlobalMapMovementChanged;
        }
    }
}
