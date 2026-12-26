// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.RoomGraph
using System.Collections.Generic;
using Assets.Core.Models.Builder.RaidGraph;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;

namespace Assets.Core.Models.Builder.Rooms
{
    public class RoomGraph
    {
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5eba9b8
        public LocationDescription LocationDescription { get; }

        // PORTED_RVA: 0x5eba9c0
        public IBuilderModel BuilderModel { get; }

        // PORTED_RVA: 0x5eba9c8
        public RoomGraph(EntityContext context, IBuilderModel builderModel, LocationDescription locationDescription)
        {
            _context = context;
            BuilderModel = builderModel;
            LocationDescription = locationDescription;
        }

        // PORTED_RVA: 0x5ebaa28
        public List<IRoom> BuildRooms(bool requireCompleteFoundament = true)
        {
            var grid = BuildGrid();
            var result = BuildRoomsByGrid(grid, requireCompleteFoundament);
            grid.Destroy();
            return result;
        }

        // PORTED_RVA: 0x5ebaa74
        private RaidGrid BuildGrid()
        {
            var grid = new RaidGrid(_context.References, BuilderModel, LocationDescription);
            grid.Build(false);
            return grid;
        }

        // PORTED_RVA: 0x5ebab00
        private List<IRoom> BuildRoomsByGrid(RaidGrid grid, bool requireCompleteFoundament)
        {
            var rooms = grid.GetRooms();
            var result = new List<IRoom>();
            foreach (var roomNodes in rooms.Values)
            {
                if (requireCompleteFoundament && HasGapsInFoundament(roomNodes))
                {
                    continue;
                }

                result.Add(new Room(_context, BuilderModel, grid, roomNodes));
            }

            return result;
        }

        // PORTED_RVA: 0x5ebbbbc
        private static bool HasGapsInFoundament(List<GridNode> roomNodes)
        {
            for (int i = 0; i < roomNodes.Count; i++)
            {
                if (roomNodes[i].FoundationCellModel.Item == null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
