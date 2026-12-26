// PORTED_CLASS: Assets.Core.Extensions.BuilderGridExtensions
namespace Assets.Core.Extensions
{
    public static class BuilderGridExtensions
    {
        // PORTED_RVA: 0x5b5bbc0
        public static void Print(this global::Assets.Core.Models.Builder.Grid.IBuilderGridModel grid)
        {
            global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.SerializableModels.IndexedItem, global::System.Collections.Generic.List<global::System.ValueTuple<int, int>>> dict =
                new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.SerializableModels.IndexedItem, global::System.Collections.Generic.List<global::System.ValueTuple<int, int>>>();
            for (int y = 0; y < grid.SizeY; y++)
            {
                for (int x = 0; x < grid.SizeX; x++)
                {
                    global::Core.Models.Builder.Grid.Cell.BuilderGridCellModel cell = grid[x, y];
                    if (cell.Item != null)
                    {
                        if (!dict.TryGetValue(cell.Item, out global::System.Collections.Generic.List<global::System.ValueTuple<int, int>> list))
                        {
                            list = new global::System.Collections.Generic.List<global::System.ValueTuple<int, int>>();
                            dict[cell.Item] = list;
                        }
                        list.Add(new global::System.ValueTuple<int, int>(x, y));
                    }
                }
            }
            foreach (global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Models.SerializableModels.IndexedItem, global::System.Collections.Generic.List<global::System.ValueTuple<int, int>>> pair in dict)
            {
            }
        }

        // PORTED_RVA: 0x5b5bfd0
        private static string PrintCells(string id, global::System.Collections.Generic.List<global::System.ValueTuple<int, int>> cells)
        {
            string result = id + ":[";
            foreach (global::System.ValueTuple<int, int> cell in cells)
            {
                result += string.Format("({0},{1})", cell.Item1, cell.Item2);
            }
            return result + "]";
        }
    }
}
