// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomsController
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomsController : ControllerBase
    {
        [SerializeField]
        private RoomsContainer _container;

        private BattleController _battleController;
        private IRoomsModel _roomsModel;
        private RoomsContext _context;
        private readonly List<RoomController> _roomViews = new List<RoomController>();
        private bool _needRebuildRooms;

        // PORTED_RVA: 0x5ebdef4
        public void Init(BattleController battleController, IRoomsModel roomsModel)
        {
            _battleController = battleController;
            _roomsModel = roomsModel;
            _context = new RoomsContext(_battleController, _container, transform);
            BuildRoomsControllers();
            Attach();
        }

        // PORTED_RVA: 0x5ebdfbc
        private void BuildRoomsControllers()
        {
            foreach (var room in _roomsModel)
            {
                var roomController = new RoomController(room, _context);
                roomController.Activate();
                _roomViews.Add(roomController);
            }
        }

        // PORTED_RVA: 0x5ebe4ac
        private void DestroyRoomsControllers()
        {
            foreach (var roomController in _roomViews)
            {
                roomController.Deactivate();
            }

            _roomViews.Clear();
        }

        // PORTED_RVA: 0x5ebe61c
        private void OnSelectedUI(Selection<UiState> self, UiState olditem, UiState newitem)
        {
            if (_context.BattleUISelection.Item != UiState.Builder || !_needRebuildRooms)
            {
                return;
            }

            _needRebuildRooms = false;
            DestroyRoomsControllers();
            BuildRoomsControllers();
        }

        // PORTED_RVA: 0x5ebe6cc
        private void OnRoomsChanged()
        {
            if (_context.BattleUISelection.Item != UiState.Builder)
            {
                _needRebuildRooms = true;
                return;
            }

            DestroyRoomsControllers();
            BuildRoomsControllers();
        }

        // PORTED_RVA: 0x5ebe33c
        private void Attach()
        {
            _context.BattleUISelection.Selected += OnSelectedUI;
            _roomsModel.Changed += OnRoomsChanged;
        }

        // PORTED_RVA: 0x5ebe778
        private void Detach()
        {
            _context.BattleUISelection.Selected -= OnSelectedUI;
            _roomsModel.Changed -= OnRoomsChanged;
        }

        // PORTED_RVA: 0x5ebe8ec
        public override void Dispose()
        {
            Detach();
            DestroyRoomsControllers();
        }

        // PORTED_RVA: 0x5ebe904
        public RoomsController()
        {
        }
    }
}
