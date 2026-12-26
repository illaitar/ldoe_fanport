// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableViewOptionsPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface ITableViewOptionsPanel
    {
        bool IsClearing { get; set; }
        bool IsLoading { get; set; }
    }
}
