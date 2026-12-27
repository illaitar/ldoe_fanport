// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.BattlerTransportListPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class BattlerTransportListPanelController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.BattlerGarage.TransportList.BattlerTransportListPanelContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.BattlerGarage.BattlerTransportViewModel _viewModel;
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTransportDescription> _panelCollection;

        // PORTED_RVA: 0x52ab248
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.BattlerGarage.BattlerTransportViewModel viewModel)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _viewModel = viewModel;
            _panelCollection = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTransportDescription>();
            Container.Root.SetSafeActive(true);
            foreach (var transport in global::Models.Model.Battler.Transport.BattlerTransportDescription.Enum)
            {
                if (_manager.References.NewMercenariesDescription.Transports.TryGetValue(transport.Id, out var transportDesc))
                {
                    _panelCollection.Add(transportDesc);
                }
            }
            InitScroll(_manager, _panelCollection);
            _manager.Player.NewMercenaries.TransportUpdated += OnTransportCollectionChanged;
        }

        // PORTED_RVA: 0x52c1844
        private void OnTransportCollectionChanged()
        {
            Container.ScrollView.ReloadAllCurrentItems();
        }

        // PORTED_RVA: 0x52c16b8
        private void InitScroll(global::Assets.Core.Manager.GameManager manager, global::System.Collections.ICollection collection)
        {
            var scrollView = Container.ScrollView;
            scrollView.ViewModel = _viewModel;
            scrollView.SetCollection(manager, collection);
            scrollView.SetScroll(Container.ContentScrollRect);
            scrollView.Content = Container.SectionsContent;
            scrollView.Setup(collection.Count);
            scrollView.AttachCurrentScroll();
        }

        // PORTED_RVA: 0x52c189c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _manager.Player.NewMercenaries.TransportUpdated -= OnTransportCollectionChanged;
            Container.ScrollView.DetachCurrentScroll();
            foreach (var item in Container.ScrollView.ItemsList)
            {
                item.Dispose();
            }
        }

        public BattlerTransportListPanelController() { }
    }
}
