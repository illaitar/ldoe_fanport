// PORTED_CLASS: LdoeClient.Models.HidingZoneGridModel.HidingZoneGridModel
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Utils;
using Models.HidingZoneGrid;
using Models.HidingZoneGridBuilder;
using Models.HidingZoneGroups;
using Models.HidingZoneGroupsBuilder;
using Models.Maths;
using Models.Model.HidingZoneDescription;

namespace LdoeClient.Models.HidingZoneGridModel
{
    public class HidingZoneGridModel : BaseHidingZoneGridModel
    {
        private readonly INow _now;
        private readonly ITickModel _tickModel;
        private readonly IHidingZoneDescription _description;
        private readonly IHidingZoneGrid _grid;
        private readonly IHidingZoneGroups _groups;
        private readonly Grid2d<HidingZoneModel> _zoneModels = new Grid2d<HidingZoneModel>();
        private readonly IPlayerEntityModel _player;
        private readonly IEnumerable<IBattleCharacterEntityModel> _characters;
        private readonly IEnumerable<(string, Vector2D, float)> _activeCharacters;

        // PORTED_RVA: 0x8991850
        public override bool HasHidingZoneGrid => true;

        // PORTED_RVA: 0x8991858
        public override IEnumerable<IHidingZoneModel> Zones
        {
            get
            {
                foreach (var (x, y) in _description.Cells)
                {
                    yield return _zoneModels.GetItem(x, y);
                }
            }
        }

        // PORTED_RVA: 0x899190c
        public override IEnumerable<(string, Vector2D, float)> ActiveCharacters => _activeCharacters;

        // PORTED_RVA: 0x898fcf0
        public HidingZoneGridModel(
            IEntitiesModel entitiesModel,
            INow now,
            ITickModel tickModel,
            IHidingZoneDescription description)
        {
            _now = now;
            _tickModel = tickModel;
            _description = description;

            IHidingZoneGridBuilder gridBuilder = new HidingZoneGridBuilder(
                description.Width,
                description.Height,
                description.CellSize,
                description.OffsetX,
                description.OffsetY,
                description.Cells);
            gridBuilder.Build();
            gridBuilder.InitializeChunk(0, description.CellsCount);
            _grid = gridBuilder.GetResult();

            IHidingZoneGroupsBuilder groupsBuilder = new HidingZoneGroupsBuilder(_grid);
            groupsBuilder.PrepareInitialize();
            groupsBuilder.InitializeChunk(_grid.Width * _grid.Height);
            groupsBuilder.Build();
            _groups = groupsBuilder.GetResult();

            foreach (var (x, y) in description.Cells)
            {
                _zoneModels.AddItem(new HidingZoneModel(x, y), x, y);
            }

            _player = entitiesModel.PlayerContainer.Server<IPlayerEntityModel>();
            _characters = entitiesModel.Containers
                .Where(cont => cont.Description.Id == "battle_character" && cont != entitiesModel.PlayerContainer)
                .Select(cont => cont.Simulated<IBattleCharacterEntityModel>())
                .Where(model => model != null)
                .Concat(new IPlayerEntityModel[] { _player });
            _activeCharacters = _characters.Select(character => (
                character.Id,
                character.MoveModel.Position,
                character.SpeedModel.CurrentSpeed / character.SpeedModel.BaseSpeed));
        }

        // PORTED_RVA: 0x8990dcc
        private ushort GetCharacterHideZoneId(IBattleCharacterEntityModel entityModel)
        {
            if (_grid.TryGetCellByPosition(entityModel.MoveModel.Position, out int x, out int y) &&
                _groups.TryGetGroupIndexByCell(x, y, out byte index))
            {
                return index;
            }

            return 256;
        }

        // PORTED_RVA: 0x899102c
        private void OnTick()
        {
            ushort playerZoneGroup = GetCharacterHideZoneId(_player);
            foreach (var character in _characters)
            {
                UpdateCharacterVisibility(character, playerZoneGroup);
            }
        }

        // PORTED_RVA: 0x89912e8
        private void UpdateCharacterVisibility(IBattleCharacterEntityModel character, ushort playerZoneGroup)
        {
            ushort hideZoneId = GetCharacterHideZoneId(character);
            if (hideZoneId == 256 || _now.Get <= character.InvisibleBlockTsField.Value)
            {
                character.SetInvisibleModel.SetVisible(true, false);
            }
            else
            {
                character.SetInvisibleModel.SetVisible(hideZoneId == playerZoneGroup, true);
            }
        }

        // PORTED_RVA: 0x89915b0
        public override void AddListeners()
        {
            _tickModel.Tick += OnTick;
        }

        // PORTED_RVA: 0x89916a0
        public override void RemoveListeners()
        {
            _tickModel.Tick -= OnTick;
        }

        // PORTED_RVA: 0x8991794
        public override Vector2D GetPositionByCell(int x, int y)
        {
            return _grid.GetPositionByCell(x, y);
        }
    }
}
