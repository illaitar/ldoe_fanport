// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Common.ReactCore;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomController : IController
    {
        private readonly IRoom _room;
        private readonly RoomsContext _context;
        private string _lastSpecialization;
        private readonly List<RoomBorderContainer> _borders = new List<RoomBorderContainer>();
        private SpecializationMarkContainer _mark;
        private Vector3 _markPosition;

        // PORTED_RVA: 0x5eb8cd8
        public RoomController(IRoom room, RoomsContext context)
        {
            _room = room;
            _context = context;
        }

        // PORTED_RVA: 0x5eb8d90
        public void Activate()
        {
            BuildBorders();
            BuildMark();
            UpdateSpecialization();
            UpdatePosition();
            UpdateActiveState();
            Attach();
        }

        // PORTED_RVA: 0x5eb8dc8
        private void BuildBorders()
        {
            var borderLines = _context.LineBordersGenerator.Generate(_room);
            foreach (var line in borderLines)
            {
                var container = Object.Instantiate(_context.RoomBorderContainer, _context.Parent);
                container.MeshFilter.sharedMesh = _context.MeshBordersGenerator.GenerateMesh(line);
                _borders.Add(container);
            }
        }

        // PORTED_RVA: 0x5eb9080
        private void BuildMark()
        {
            _mark = Object.Instantiate(_context.SpecializationMarkContainer, _context.Parent);
            var pos = FindLeftUpPosition();
            _markPosition = new Vector3(pos.x, 0f, pos.z);
        }

        // PORTED_RVA: 0x5eb9144
        private void UpdateSpecialization()
        {
            _lastSpecialization = _room.GetRoomInfo().Item1;
            if (!_context.Description.Specializations.TryGetValue(_lastSpecialization, out var specView))
            {
                return;
            }

            foreach (var border in _borders)
            {
                border.MeshRenderer.material.color = specView.Color;
            }

            if (!string.IsNullOrEmpty(specView.SpriteId))
            {
                _mark.SetSprite(_context.LoadManager.GetSprite(specView.SpriteId));
            }
        }

        // PORTED_RVA: 0x5eb93f4
        private void UpdatePosition()
        {
            if (_context.TabSelection.Item == null)
            {
                return;
            }

            if (!_context.Description.BuilderCategories.TryGetValue(_context.TabSelection.Item.Description.Id, out var catDescr))
            {
                return;
            }

            foreach (var border in _borders)
            {
                border.transform.localPosition = Vector3.up * catDescr.BorderHeight;
            }

            _mark.SetPosition(_markPosition + Vector3.up * catDescr.MarkHeight);
        }

        // PORTED_RVA: 0x5eb976c
        private void UpdateActiveState()
        {
            bool showBorders = _context.BattleUISelection.Item == UiState.Builder &&
                               _context.TabSelection.Item != null &&
                               _context.Description.BuilderCategories.ContainsKey(_context.TabSelection.Item.Description.Id);

            string specId = _room.GetRoomInfo().Item1;
            bool showMark = showBorders &&
                            _context.Description.Specializations.ContainsKey(specId) &&
                            !string.IsNullOrEmpty(_context.Description.Specializations[specId].SpriteId);

            foreach (var border in _borders)
            {
                border.gameObject.SetSafeActive(showBorders);
            }

            _mark.SetSafeActive(showMark);
        }

        // PORTED_RVA: 0x5eba2a8
        private void OnRoomModelChanged(IRoom room)
        {
            if (!_room.WasBroken && _room.GetRoomInfo().Item1 != _lastSpecialization)
            {
                UpdateSpecialization();
            }
        }

        // PORTED_RVA: 0x5eba3d8
        private void OnTabSelected(Selection<BuilderUiTabControllerBase> self, BuilderUiTabControllerBase oldItem, BuilderUiTabControllerBase newItem)
        {
            UpdatePosition();
            UpdateActiveState();
        }

        // PORTED_RVA: 0x5eba3f0
        private void OnUiTypeSelected(Selection<UiState> self, UiState olditem, UiState newitem)
        {
            if (newitem == UiState.Builder)
            {
                UpdateActiveState();
            }
        }

        // PORTED_RVA: 0x5eb9b78
        private void Attach()
        {
            _room.Changed += OnRoomModelChanged;
            _context.TabSelection.Selected += OnTabSelected;
        }

        // PORTED_RVA: 0x5eba474
        private void Detach()
        {
            _room.Changed -= OnRoomModelChanged;
            if (_context.TabSelection != null)
            {
                _context.TabSelection.Selected -= OnTabSelected;
            }
            else if (_context.BattleUISelection != null)
            {
                _context.BattleUISelection.Selected -= OnUiTypeSelected;
            }
        }

        // PORTED_RVA: 0x5eb9d70
        private Vector3 FindLeftUpPosition()
        {
            if (_room.RoomNodes.Count == 0)
            {
                return Vector3.zero;
            }

            var leftUpNode = _room.RoomNodes.First();
            foreach (var node in _room.RoomNodes)
            {
                if (node.SpaceIndex > leftUpNode.SpaceIndex)
                {
                    leftUpNode = node;
                }
            }

            return leftUpNode.GetWorldCenterPosition(_context.LocationModel);
        }

        // PORTED_RVA: 0x5eba6a8
        private void DestroyBorders()
        {
            foreach (var border in _borders)
            {
                if (border.MeshFilter != null)
                {
                    var mesh = border.MeshFilter.sharedMesh;
                    border.MeshFilter.sharedMesh = null;
                    if (mesh != null)
                    {
                        Object.Destroy(mesh);
                    }
                }

                Object.Destroy(border.gameObject);
            }

            _borders.Clear();
        }

        // PORTED_RVA: 0x5eba924
        private void DestroyMark()
        {
            Object.Destroy(_mark.gameObject);
        }

        // PORTED_RVA: 0x5eba998
        public void Deactivate()
        {
            Detach();
            DestroyBorders();
            DestroyMark();
        }
    }
}
