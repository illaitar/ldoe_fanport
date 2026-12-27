// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.BarracksMercenariesListPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class BarracksMercenariesListPanelController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenariesListPanelContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel _viewModel;

        // PORTED_RVA: 0x52b5f0c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Barracks.BarracksMercenaryViewModel viewModel)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _viewModel = viewModel;
            InitScroll(_manager);
            Container.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x52bab08
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> GetCollection()
        {
            var list = global::System.Linq.Enumerable.ToList(
                global::System.Linq.Enumerable.Select(
                    _manager.References.NewMercenariesDescription.Mercenaries,
                    mercenaryDescription => mercenaryDescription.Value));
            list.Sort(SortByAvailable);
            return list;
        }

        // PORTED_RVA: 0x52b683c
        public void Reload()
        {
            Container.ScrollView.ReloadAllCurrentItems();
        }

        // PORTED_RVA: 0x52baccc
        private int SortByAvailable(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription1, global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription mercenaryDescription2)
        {
            var mercenaries = _manager.Player.NewMercenaries;
            var m1 = mercenaries.GetMercenary(mercenaryDescription1.Id);
            var m2 = mercenaries.GetMercenary(mercenaryDescription2.Id);
            if (m1.IsLeft && m2.IsRight)
            {
                return 1;
            }
            if (m1.IsRight && m2.IsLeft)
            {
                return -1;
            }
            return 0;
        }

        // PORTED_RVA: 0x52ba9d8
        private void InitScroll(global::Assets.Core.Manager.GameManager manager)
        {
            var collection = GetCollection();
            var scrollView = Container.ScrollView;
            scrollView.ViewModel = _viewModel;
            scrollView.SetCollection(manager, collection);
            scrollView.SetScroll(Container.ContentScrollRect);
            scrollView.Content = Container.SectionsContent;
            scrollView.Setup(collection.Count);
            scrollView.AttachCurrentScroll();
        }

        // PORTED_RVA: 0x52baf0c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Container.ScrollView.DetachCurrentScroll();
            foreach (var item in Container.ScrollView.ItemsList)
            {
                item.Dispose();
            }
            CallDisposed();
        }

        public BarracksMercenariesListPanelController() { }
    }
}
