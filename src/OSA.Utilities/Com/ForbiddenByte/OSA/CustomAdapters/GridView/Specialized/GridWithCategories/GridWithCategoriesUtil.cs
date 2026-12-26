// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.GridWithCategoriesUtil
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories
{
    public class GridWithCategoriesUtil
    {
        // PORTED_RVA: 0x66d2dfc
        private static T CreateItemModelForRowCompletion<T>(global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICategoryModel parentCategory)
            where T : global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICellModel, new()
        {
            T cell = new T();
            cell.ParentCategory = parentCategory;
            cell.Id = -1;
            cell.Type = global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.CellType.FOR_ROW_COMPLETION;
            return cell;
        }

        // PORTED_RVA: 0x66d3068
        private static T CreateItemModelInRowSeparatingCategories<T>(global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICategoryModel parentCategory)
            where T : global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICellModel, new()
        {
            T cell = new T();
            cell.ParentCategory = parentCategory;
            cell.Id = -1;
            cell.Type = global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.CellType.IN_ROW_SEPARATING_CATEGORIES;
            return cell;
        }

        // PORTED_RVA: 0x66d2950
        public static void ConvertCategoriesToListOfItemModels<TCategory, TCell>(int itemSlotsPerRow, global::System.Collections.Generic.List<TCategory> categories, out global::System.Collections.Generic.List<TCell> cells)
            where TCategory : global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICategoryModel
            where TCell : global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICellModel, new()
        {
            cells = new global::System.Collections.Generic.List<TCell>();
            for (int i = 0; i < categories.Count; ++i)
            {
                var cat = categories[i];
                for (int j = 0; j < itemSlotsPerRow; ++j)
                    cells.Add(CreateItemModelInRowSeparatingCategories<TCell>(cat));

                for (int j = 0; j < cat.Count; ++j)
                    cells.Add((TCell)cat[j]);

                while (cells.Count % itemSlotsPerRow != 0)
                    cells.Add(CreateItemModelForRowCompletion<TCell>(cat));
            }
        }

        // PORTED_RVA: 0x904d274
        public GridWithCategoriesUtil()
        {
        }
    }
}
