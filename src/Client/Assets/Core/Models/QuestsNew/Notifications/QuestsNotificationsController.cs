// PORTED_CLASS: Assets.Core.Models.QuestsNew.Notifications.QuestsNotificationsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Content;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew.View;

namespace Assets.Core.Models.QuestsNew.Notifications
{
    public class QuestsNotificationsController : BaseCoreController
    {
        private readonly IEntityContext _context;
        private readonly GameManagerModelView _modelView;
        private readonly QuestsCollection _quests;

        // PORTED_RVA: 0x5c777a8
        public QuestsNotificationsController(IEntityContext context)
        {
            _context = context;
            _modelView = context.ModelView;
            _quests = context.Player.QuestsCollection;
        }

        // PORTED_RVA: 0x5c778e8
        protected override void OnActivate()
        {
            _quests.QuestCompleted += OnQuestCompleted;
        }

        // PORTED_RVA: 0x5c77974
        private void OnQuestCompleted(string questId)
        {
            TryToCreateNotifyDialog(_quests.GetQuestInfo(questId).Description);
        }

        // PORTED_RVA: 0x5c77a38
        private void TryToCreateNotifyDialog(IQuestViewDescription questDescription)
        {
            if ((questDescription.DisplayOptions & QuestViewDisplayOptions.ShowNotify) == 0)
            {
                return;
            }

            bool isChapterCompleted = _context.Player.TrophyRoad.TryGetChapterByQuest(questDescription.Id, out ITrophyRoadChapter chapter) && chapter.Completed;
            ContentView contentView = _context.References.ContentViews[questDescription.CompleteQuestNotifyDescription];
            Dictionary<string, object> dialogParamsDict = new Dictionary<string, object>
            {
                { "is_chapter_completed", isChapterCompleted },
                { "complete_chapter_notify_description", chapter != null ? chapter.Description.CompleteChapterNotify : null },
                { "quest_view_description", questDescription },
                { "notify_description", contentView.ParamsNode }
            };
            DialogParams dialogParams = new DialogParams("quest_new_completed_notify_dialog", dialogParamsDict);
            _modelView.DecorativeNotifyQueue.Enqueue("quest_new_completed_notify_dialog", () => _modelView.DialogsModel.ShowOverlayDialog(dialogParams));
        }

        // PORTED_RVA: 0x5c7807c
        protected override void OnDeactivate()
        {
            _quests.QuestCompleted -= OnQuestCompleted;
        }
    }
}
