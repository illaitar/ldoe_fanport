// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterPool : TemplateViewPool<TrophyRoadChapterController, NewTrophyRoadChapterContainer>
    {
        private readonly GameManager _manager;
        private readonly TrophyRoadCellFactory _cellFactory;
        private readonly TrophyRoadQuestPool _questPool;
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly NewTrophyRoadDialogContainer _view;

        // PORTED_RVA: 0x4d9b708
        public TrophyRoadChapterPool(GameManager manager, NewTrophyRoadDialogContainer view, TrophyRoadQuestPool questPool, TrophyRoadDialogModel dialogModel, TrophyRoadCellFactory cellFactory)
            : base(view.ChapterTemplate, view.ChapterStock)
        {
            _manager = manager;
            _view = view;
            _questPool = questPool;
            _dialogModel = dialogModel;
            _cellFactory = cellFactory;
        }

        // PORTED_RVA: 0x4d9d518
        protected override void BuildView(NewTrophyRoadChapterContainer view)
        {
            view.Build(_view.ChapterProgressTemplate);
        }

        // PORTED_RVA: 0x4d9d544
        protected override TrophyRoadChapterController CreateItem(NewTrophyRoadChapterContainer view)
        {
            return new TrophyRoadChapterController(_manager, view, _questPool, _cellFactory, _dialogModel, _view.ChapterProgress);
        }
    }
}
