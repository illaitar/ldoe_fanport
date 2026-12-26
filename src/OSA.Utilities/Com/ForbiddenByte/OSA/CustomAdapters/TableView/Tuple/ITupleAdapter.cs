// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.ITupleAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple
{
    public interface ITupleAdapter : global::Com.ForbiddenByte.OSA.Core.IOSA, global::frame8.Logic.Misc.Visual.UI.IScrollRectProxy, global::UnityEngine.EventSystems.IInitializePotentialDragHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IBeginDragHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IEndDragHandler, global::UnityEngine.EventSystems.IScrollHandler
    {
        event global::System.Action<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleValueViewsHolder> ValueClicked;
        event global::System.Action<global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleValueViewsHolder, object> ValueChangedFromInput;
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleParams TupleParameters { get; }
        global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.ITupleAdapterSizeHandler SizeHandler { get; set; }
        void ResetWithTuple(global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITuple tupleModel, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.ITableColumns columnsProvider);
        void ForceUpdateValueViewsHolderIfVisible(int withItemIndex);
        void ForceUpdateValueViewsHolder(global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.Tuple.TupleValueViewsHolder vh);
        void OnWillBeRecycled(float newSize);
    }
}
