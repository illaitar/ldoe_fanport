// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface IColumnInfo
    {
        string Name { get; set; }
        string DisplayName { get; set; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueType ValueType { get; }
        global::System.Type EnumValueType { get; }
        float Size { get; }
    }
}
