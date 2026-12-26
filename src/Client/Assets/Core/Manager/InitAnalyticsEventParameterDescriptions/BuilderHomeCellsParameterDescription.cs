// PORTED_CLASS: Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.BuilderHomeCellsParameterDescription
using Extensions;

namespace Assets.Core.Manager.InitAnalyticsEventParameterDescriptions
{
    public sealed class BuilderHomeCellsParameterDescription : global::Assets.Core.Models.Description.TypedDescription, global::Assets.Core.Manager.InitAnalyticsEventParameterDescriptions.IInitAnalyticsEventParameterDescription, global::Assets.Core.Models.Description.ITypedDescription, global::Assets.Core.Models.Description.IDescription, global::Assets.Core.Models.Identified.IIdentified, global::Core.Models.Typed.ITyped
    {
        private readonly string _mode;

        // PORTED_RVA: 0x58c19cc
        public BuilderHomeCellsParameterDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _mode = descrNode.GetString("mode", "");
        }

        // PORTED_RVA: 0x58c1a6c
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<string, object>> GetAsync(global::Assets.Core.Manager.GameManager manager)
        {
            string homeLocationId = manager.Player.GlobalMapMovement.HomeLocationId;
            if (!manager.Player.Context.GlobalMap.TryGetLocation(homeLocationId, out global::Assets.Core.Models.Users.LocationModel location) || location.BuilderModel == null)
            {
                return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, -1));
            }

            global::Assets.Core.Models.Builder.IBuilderModel builder = location.BuilderModel;
            global::Assets.Core.Models.Builder.Grid.IBuilderGridModel grid = builder.FurnitureGrid;
            if (grid == null)
            {
                return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, -1));
            }

            int result;
            if (_mode == "free")
            {
                result = CalculateFree(builder, grid);
            }
            else if (_mode == "occupied")
            {
                result = CalculateOccupied(grid);
            }
            else if (_mode == "total")
            {
                result = CalculateTotal(builder, grid);
            }
            else
            {
                result = -1;
            }

            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(new global::System.ValueTuple<string, object>(Id, result));
        }

        // PORTED_RVA: 0x58c203c
        private static int CalculateTotal(global::Assets.Core.Models.Builder.IBuilderModel builder, global::Assets.Core.Models.Builder.Grid.IBuilderGridModel grid)
        {
            int count = 0;
            for (int y = 0; y < grid.SizeY; y++)
            {
                for (int x = 0; x < grid.SizeX; x++)
                {
                    if (IsCellAvailable(builder, x, y))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        // PORTED_RVA: 0x58c1e94
        private static int CalculateOccupied(global::Assets.Core.Models.Builder.Grid.IBuilderGridModel grid)
        {
            int count = 0;
            for (int y = 0; y < grid.SizeY; y++)
            {
                for (int x = 0; x < grid.SizeX; x++)
                {
                    if (grid[x, y].Item != null)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        // PORTED_RVA: 0x58c1ccc
        private static int CalculateFree(global::Assets.Core.Models.Builder.IBuilderModel builder, global::Assets.Core.Models.Builder.Grid.IBuilderGridModel grid)
        {
            int count = 0;
            for (int y = 0; y < grid.SizeY; y++)
            {
                for (int x = 0; x < grid.SizeX; x++)
                {
                    if (grid[x, y].Item == null && IsCellAvailable(builder, x, y))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        // PORTED_RVA: 0x58c2194
        private static bool IsCellAvailable(global::Assets.Core.Models.Builder.IBuilderModel builder, int x, int y)
        {
            return !builder.IsCellLocked(x, y) && !builder.IsCellDisabled(x, y);
        }
    }
}
