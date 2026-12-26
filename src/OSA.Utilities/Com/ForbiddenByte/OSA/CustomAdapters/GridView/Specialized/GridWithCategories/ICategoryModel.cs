// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICategoryModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories
{
    public interface ICategoryModel
    {
        int Count { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.GridView.Specialized.GridWithCategories.ICellModel this[int index] { get; }
    }
}
