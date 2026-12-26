// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.QuestMapRadiusComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class QuestMapRadiusComponentController : MapRadiusComponentController
    {
        private readonly QuestMapRadiusComponentDescription _questComponentDescription;
        private QuestsCollection _playerQuests;
        private ITask _currentTask;

        // PORTED_RVA: 0x4b1a534
        public QuestMapRadiusComponentController(
            BattleContext context,
            ILocationObjectContainer container,
            LocationObjectModel locationObject,
            QuestMapRadiusComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _questComponentDescription = componentDescription;
        }

        // PORTED_RVA: 0x4b1a5c8
        protected override void OnInit()
        {
            _playerQuests = _context.Player.QuestsCollection;
            base.OnInit();
            if (_playerQuests.ContainsQuest(_questComponentDescription.QuestId))
            {
                if (_playerQuests.GetActiveQuest(_questComponentDescription.QuestId).State != QuestNodeState.Completed)
                {
                    AttachTask();
                }
            }

            _playerQuests.AddEvent += OnQuestAdded;
            _playerQuests.CancelEvent += OnQuestRemoved;
        }

        // PORTED_RVA: 0x4b1aad4
        private void OnQuestAdded(IQuestInfo questInfo)
        {
            if (questInfo.Id != _questComponentDescription.QuestId || _currentTask != null)
            {
                return;
            }

            UpdateMinimapIconVisible();
            AttachTask();
        }

        // PORTED_RVA: 0x4b1abb0
        private void OnQuestRemoved(IQuest quest)
        {
            if (quest.Id == _questComponentDescription.QuestId && _playerQuests.ContainsQuest(_questComponentDescription.QuestId))
            {
                UpdateMinimapIconVisible();
                DetachTask();
            }
        }

        // PORTED_RVA: 0x4b1a7a4
        private void AttachTask()
        {
            IQuest quest = _playerQuests.GetActiveQuest(_questComponentDescription.QuestId);
            if (quest != null && quest.Tasks.TryGetValue(_questComponentDescription.TaskId, out _currentTask))
            {
                _currentTask.ChangedEvent += OnTaskChanged;
                _currentTask.StartEvent += OnTaskChanged;
                _currentTask.FinishEvent += OnTaskChanged;
            }
        }

        // PORTED_RVA: 0x4b1aca8
        private void DetachTask()
        {
            if (_currentTask != null)
            {
                _currentTask.ChangedEvent -= OnTaskChanged;
                _currentTask.StartEvent -= OnTaskChanged;
                _currentTask.FinishEvent -= OnTaskChanged;
                _currentTask = null;
            }
        }

        // PORTED_RVA: 0x4b1aed4
        private void OnTaskChanged(string taskId)
        {
            UpdateMinimapIconVisible();
        }

        // PORTED_RVA: 0x4b1aed8
        protected override bool Check()
        {
            return CheckQuestTask() && base.Check();
        }

        // PORTED_RVA: 0x4b1b154
        protected override bool CheckUpdatable()
        {
            return false;
        }

        // PORTED_RVA: 0x4b1af00
        private bool CheckQuestTask()
        {
            if (!_playerQuests.ContainsQuest(_questComponentDescription.QuestId))
            {
                return false;
            }

            IQuest quest = _playerQuests.GetActiveQuest(_questComponentDescription.QuestId);
            if (quest.State != QuestNodeState.InProcess)
            {
                return false;
            }

            return quest.Tasks[_questComponentDescription.TaskId].State == TaskState.InProcess;
        }

        // PORTED_RVA: 0x4b1b15c
        protected override void OnDispose()
        {
            _context.Player.QuestsCollection.AddEvent -= OnQuestAdded;
            _context.Player.QuestsCollection.CancelEvent -= OnQuestRemoved;
            DetachTask();
            base.OnDispose();
        }
    }
}
