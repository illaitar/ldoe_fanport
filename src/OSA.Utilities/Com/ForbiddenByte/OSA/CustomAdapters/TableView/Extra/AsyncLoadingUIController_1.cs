// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Extra.AsyncLoadingUIController`1
using UnityEngine;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Extra
{
    public class AsyncLoadingUIController<TTuple> where TTuple : ITuple, new()
    {
        private ITableAdapter _Adapter;
        private AsyncBufferredTableData<TTuple> _AsyncData;
        private static int _NumInstances;
        private int _ID = _NumInstances++;

        // PORTED_RVA: 0x794f75c
        public AsyncLoadingUIController(ITableAdapter tableAdapter, AsyncBufferredTableData<TTuple> data)
        {
            _Adapter = tableAdapter;
            _AsyncData = data;

            _AsyncData.Source.LoadingSessionStarted += OnAsyncDataLoadingStarted;
            _AsyncData.Source.SingleTaskFinished += OnAsyncDataSingleTaskFinished;
            _AsyncData.Source.LoadingSessionEnded += OnAsyncDataLoadingSessionEnded;
        }

        // PORTED_RVA: 0x794f9a8
        public void BeginListeningForSelfDisposal()
        {
            _Adapter.ItemsRefreshed += OnAdapterItemsRefreshed;
        }

        // PORTED_RVA: 0x794fa94
        private void OnAsyncDataLoadingStarted()
        {
            if (_Adapter.Options != null)
                _Adapter.Options.IsLoading = true;
        }

        // PORTED_RVA: 0x794fc28
        private void OnAsyncDataSingleTaskFinished(AsyncBufferredDataSource<TTuple>.LoadingTask task)
        {
            if (_Adapter == null || !_Adapter.IsInitialized)
            {
                Dispose();
                return;
            }

            _Adapter.RefreshRange(task.FirstItemIndex, task.CountToRead);
        }

        // PORTED_RVA: 0x794fd8c
        private void OnAsyncDataLoadingSessionEnded()
        {
            if (_Adapter == null || !_Adapter.IsInitialized)
            {
                Dispose();
                return;
            }

            if (_Adapter.Options != null)
                _Adapter.Options.IsLoading = false;
        }

        // PORTED_RVA: 0x794ffc0
        private void OnAdapterItemsRefreshed(int prevCount, int newCount)
        {
            if (_Adapter.Tuples == _AsyncData && _Adapter.Columns == _AsyncData.Columns)
                return;

            int activeTasks = _AsyncData.Source.CurrentlyLoadingTasksCount;
            if (activeTasks > 0)
                _AsyncData.Source.ClearAllRunningTasks();

            if (_AsyncData.Source.ShowLogs)
                Debug.Log("AsyncLoadingUIController #" + _ID + ": OnAdapterItemsRefreshed(count " + prevCount + " -> " + newCount + ") : Clearing all " + activeTasks + " active tasks and disposing self");

            Dispose();
        }

        // PORTED_RVA: 0x7950404
        private void Dispose()
        {
            if (_AsyncData != null && _AsyncData.Source != null)
            {
                _AsyncData.Source.LoadingSessionStarted -= OnAsyncDataLoadingStarted;
                _AsyncData.Source.SingleTaskFinished -= OnAsyncDataSingleTaskFinished;
                _AsyncData.Source.LoadingSessionEnded -= OnAsyncDataLoadingSessionEnded;
            }

            if (_Adapter != null)
                _Adapter.ItemsRefreshed -= OnAdapterItemsRefreshed;

            _Adapter = null;
            _AsyncData = null;
        }
    }
}
