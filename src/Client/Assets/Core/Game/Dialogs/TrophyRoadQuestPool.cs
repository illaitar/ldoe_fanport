// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadQuestPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadQuestPool : TemplateViewPool<TrophyRoadQuestBinder, NewTrophyRoadQuestContainer>
    {
        private readonly GameManager _manager;
        private readonly TrophyRoadCellFactory _cellFactory;
        private readonly VisualTreeAsset _taskTemplate;

        // PORTED_RVA: 0x4d7422c
        public TrophyRoadQuestPool(GameManager manager, NewTrophyRoadDialogContainer view, TrophyRoadCellFactory cellFactory)
            : base(view.QuestTemplate, view.QuestStock)
        {
            _manager = manager;
            _cellFactory = cellFactory;
            _taskTemplate = view.TaskTemplate;
        }

        // PORTED_RVA: 0x4d742c8
        protected override void BuildView(NewTrophyRoadQuestContainer view)
        {
            view.Build();
        }

        // PORTED_RVA: 0x4d742dc
        protected override TrophyRoadQuestBinder CreateItem(NewTrophyRoadQuestContainer view)
        {
            return new TrophyRoadQuestBinder(_manager, view, _cellFactory, _taskTemplate);
        }
    }
}
