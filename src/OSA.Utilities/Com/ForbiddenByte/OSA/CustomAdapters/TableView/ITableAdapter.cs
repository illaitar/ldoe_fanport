// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView
{
    public interface ITableAdapter : global::Com.ForbiddenByte.OSA.Core.IOSA, global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IScrollHandler
    {
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableParams TableParameters { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableViewOptionsPanel Options { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITupleProvider Tuples { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableColumns Columns { get; }
        void RefreshRange(int firstIndex, int count);
    }
}
