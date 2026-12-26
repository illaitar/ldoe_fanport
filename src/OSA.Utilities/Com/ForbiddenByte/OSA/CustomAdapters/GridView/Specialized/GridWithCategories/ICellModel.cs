// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICellModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories
{
    public interface ICellModel
    {
        global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICategoryModel ParentCategory { get; set; }
        int Id { get; set; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.CellType Type { get; set; }
    }
}
