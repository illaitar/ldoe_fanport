// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface ITuple
    {
        int Length { get; }
        object GetValue(int index);
        void SetValue(int index, object value);
        void ResetValues(global::System.Collections.IList newValues, bool cloneList);
    }
}
