// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.QuestRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class QuestRequirementObserver : RequirementObserver<IQuestRequirement>
    {
        private readonly QuestsCollection _questsCollection;
        private readonly string _questId;
        private readonly string _taskId;

        // PORTED_RVA: 0x47be54c
        public QuestRequirementObserver(IEntity entity, IQuestRequirement requirement)
            : base(entity, requirement)
        {
            _questsCollection = entity.Context.Player.QuestsCollection;
            _questId = requirement.Quest;
            _taskId = requirement.Task;
        }

        // PORTED_RVA: 0x47be72c
        protected override void OnAttach()
        {
            _questsCollection.AddEvent += OnQuestAdded;
            _questsCollection.QuestCompleted += OnQuestChanged;
            _questsCollection.CancelEvent += OnQuestCancel;
            _questsCollection.TaskStateChanged += OnQuestTaskChanged;
        }

        // PORTED_RVA: 0x47be8d0
        protected override void OnDetach()
        {
            _questsCollection.AddEvent -= OnQuestAdded;
            _questsCollection.QuestCompleted -= OnQuestChanged;
            _questsCollection.CancelEvent -= OnQuestCancel;
            _questsCollection.TaskStateChanged -= OnQuestTaskChanged;
        }

        // PORTED_RVA: 0x47bea74
        private void OnQuestCancel(IQuest questInfo)
        {
            if (questInfo.Id == _questId)
            {
                CheckRequirement();
            }
        }

        // PORTED_RVA: 0x47beb58
        private void OnQuestAdded(IQuestInfo questInfo)
        {
            if (questInfo.Id == _questId)
            {
                CheckRequirement();
            }
        }

        // PORTED_RVA: 0x47bec04
        private void OnQuestTaskChanged(string questId, string taskId)
        {
            if (questId == _questId && (string.IsNullOrEmpty(_taskId) || taskId == _taskId))
            {
                CheckRequirement();
            }
        }

        // PORTED_RVA: 0x47beb24
        private void OnQuestChanged(string questId)
        {
            if (questId == _questId)
            {
                CheckRequirement();
            }
        }

        // PORTED_RVA: 0x47bec6c
        private void CheckRequirement()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }
    }
}
