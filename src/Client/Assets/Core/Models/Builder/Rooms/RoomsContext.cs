// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomsContext
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomsContext
    {
        private readonly BattleController _battleController;
        private readonly RoomsContainer _roomsContainer;

        // PORTED_RVA: 0x5ebd478
        public RoomBordersGenerator LineBordersGenerator { get; }

        // PORTED_RVA: 0x5ebd480
        public RoomBorderMeshGenerator MeshBordersGenerator { get; }

        // PORTED_RVA: 0x5ebd488
        public Selection<BuilderUiTabControllerBase> TabSelection =>
            _battleController.BattleUiController.Container.BuilderUiController.SelectedTab;

        // PORTED_RVA: 0x5ebd4bc
        public Selection<UiState> BattleUISelection => _battleController.BattleUiModelView.UiSelection;

        // PORTED_RVA: 0x5ebd4e4
        public RoomBorderContainer RoomBorderContainer => _roomsContainer.RoomBorderContainer;

        // PORTED_RVA: 0x5ebd4fc
        public SpecializationMarkContainer SpecializationMarkContainer => _roomsContainer.SpecializationMarkContainer;

        // PORTED_RVA: 0x5ebd514
        public Transform Parent { get; }

        // PORTED_RVA: 0x5ebd51c
        public RoomsViewDescription Description { get; }

        // PORTED_RVA: 0x5ebd524
        public LoadManager LoadManager => _battleController.Manager.LoadManager;

        // PORTED_RVA: 0x5ebd548
        public LocationModel LocationModel => _battleController.Location;

        // PORTED_RVA: 0x5ebd560
        public RoomsContext(BattleController battleController, RoomsContainer roomsContainer, Transform parent)
        {
            _battleController = battleController;
            _roomsContainer = roomsContainer;
            var contentView = _battleController.Manager.References.ContentViews["rooms_view_settings"];
            Description = new RoomsViewDescription(string.Empty, contentView.ParamsNode);
            LineBordersGenerator = new RoomBordersGenerator(_battleController.Location.BuilderModel, _battleController.BuilderController, Description.OffsetBorderInsideRoom);
            MeshBordersGenerator = new RoomBorderMeshGenerator(Description.BorderWidth);
            Parent = parent;
        }
    }
}
