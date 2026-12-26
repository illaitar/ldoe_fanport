// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadTabsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;
using Common.ReactCoreExtensions;
using Common.ReactCoreExtensions.Controllers;
using Common.ReactCoreExtensions.EventCollections;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadTabsController : DictionaryGroupController<ITrophyRoadSection>
    {
        private const string ClickSoundId = "sounds_interface_main_click";

        private readonly GameManager _manager;
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly NewTrophyRoadDialogContainer _view;

        // PORTED_RVA: 0x4da6868
        public TrophyRoadTabsController(GameManager manager, TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
            : base(CollectSections(manager.Player.TrophyRoad, view))
        {
            _manager = manager;
            _dialogModel = dialogModel;
            _view = view;
        }

        // PORTED_RVA: 0x4da6e3c
        protected override IController CreateController(ITrophyRoadSection section, bool isNew)
        {
            return new TrophyRoadTabController(
                _manager,
                _dialogModel.SectionSelection,
                section,
                GetTabView(),
                _view.TabNotifications,
                _view.TabStock,
                PlayClickSound);
        }

        // PORTED_RVA: 0x4da6f44
        private TrophyRoadTabContainer GetTabView()
        {
            if (_view.TabStock.Count == 0)
            {
                return CreateTabView();
            }

            TrophyRoadTabContainer tabView = _view.TabStock.Pop();
            _view.Tabs.Add(tabView);
            return tabView;
        }

        // PORTED_RVA: 0x4da6fe8
        private TrophyRoadTabContainer CreateTabView()
        {
            TrophyRoadTabContainer tabView = UiToolkitViewUtils.Clone<TrophyRoadTabContainer>(_view.TabTemplate, _view.Tabs);
            tabView.Build();
            return tabView;
        }

        // PORTED_RVA: 0x4da7058
        private void PlayClickSound()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound(ClickSoundId);
            }
        }

        // PORTED_RVA: 0x4da691c
        private static ICollectionUnitModels<ITrophyRoadSection> CollectSections(ITrophyRoadModel model, NewTrophyRoadDialogContainer view)
        {
            EventList<ITrophyRoadSection> list = new EventList<ITrophyRoadSection>(model.Sections.Count);
            if (view.Tabs == null || view.TabTemplate == null)
            {
                return list;
            }

            foreach (ITrophyRoadSection section in model.Sections.Values)
            {
                list.Add(section);
            }

            return list;
        }
    }
}
