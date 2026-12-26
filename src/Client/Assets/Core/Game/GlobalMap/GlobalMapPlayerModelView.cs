// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPlayerModelView
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class GlobalMapPlayerModelView
    {
        public EnterLocationHandler EnteredLocation;

        private readonly GameManagerModelView _modelView;

        private readonly GlobalMapUiController _globalMapUiController;

        private readonly Selection<MapPoint> _mapPointSelection;

        private const string _goToLocationDialogId = "go_to_location";

        // PORTED_RVA: 0x4839c94
        // PORTED_RVA: 0x4839d30
        public event Action EnteringLocationStatusChanged;

        // PORTED_RVA: 0x4839dcc
        // PORTED_RVA: 0x4839dd4
        public bool IsEnteringLocation { get; private set; }

        // PORTED_RVA: 0x4833b04
        public GlobalMapPlayerModelView(GameManagerModelView modelView, GlobalMapUiController globalMapUiController)
        {
            _modelView = modelView;
            _globalMapUiController = globalMapUiController;
            _mapPointSelection = new Selection<MapPoint>();
            _mapPointSelection.Selected += OnMapPointSelected;
            _modelView.DialogsModel.DialogHide += OnDialogHide;
        }

        // PORTED_RVA: 0x4839ddc
        public void EnterLocation()
        {
            CallEnteredLocation();
        }

        // PORTED_RVA: 0x4839df8
        private void CallEnteredLocation()
        {
            EnteredLocation?.Invoke();
        }

        // PORTED_RVA: 0x4839e14
        // PORTED_RVA: 0x483a070
        // PORTED_RVA: 0x483a544
        public async void SelectMapPoint(MapPoint mapPoint)
        {
            _mapPointSelection.Item = mapPoint;
            if (!_modelView.DialogsModel.IsDialogOpen("go_to_location"))
            {
                await _modelView.DialogsModel.ShowDialogAsync(new DialogParams("go_to_location", new Dictionary<string, object>
                {
                    { "map_point_selection", _mapPointSelection },
                    { "map_point", mapPoint }
                }));
            }
        }

        // PORTED_RVA: 0x4831d40
        public void SetEnteringLocationStatus(bool isEnteringLocation)
        {
            IsEnteringLocation = isEnteringLocation;
            EnteringLocationStatusChanged?.Invoke();
        }

        // PORTED_RVA: 0x4839ed4
        private void OnMapPointSelected(Selection<MapPoint> self, MapPoint oldItem, MapPoint newItem)
        {
            if (newItem == null)
            {
                _globalMapUiController.Container.MapCameraDrag.Unselect();
            }
            else
            {
                _globalMapUiController.Container.MapCameraDrag.SelectTo(newItem.Position, oldItem == null);
            }
        }

        // PORTED_RVA: 0x4839f38
        private void OnDialogHide(string dialogId)
        {
            if (dialogId == "go_to_location")
            {
                _mapPointSelection.Item = null;
            }
        }

        // PORTED_RVA: 0x4839fd0
        public void Dispose()
        {
            _modelView.DialogsModel.DialogHide -= OnDialogHide;
            EnteredLocation = null;
        }
    }
}
