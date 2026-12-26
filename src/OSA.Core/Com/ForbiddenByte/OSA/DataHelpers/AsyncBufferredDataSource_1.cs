// PORTED_CLASS: Com.ForbiddenByte.OSA.DataHelpers.AsyncBufferredDataSource`1

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Com.ForbiddenByte.OSA.DataHelpers
{
    public class AsyncBufferredDataSource<T> where T : new()
    {
        public delegate void Loader(T[] intoExistingValues, int firstItemIndex, int countToRead, Action onDone);

        public class LoadingTask
        {
            public readonly int FirstItemIndex;
            public readonly int CountToRead;
            public readonly T[] Buffer;
            private readonly Loader _Loader;
            private readonly Action<LoadingTask> _OnFinished;

            public int LastItemIndexExcl
            {
                // PORTED_RVA: 0x7455f24
                get { return FirstItemIndex + CountToRead; }
            }

            // PORTED_RVA: 0x7455f30
            public LoadingTask(T[] intoExistingModels, int firstItemIndex, int countToRead, Loader loaderFunction, Action<LoadingTask> onFinished)
            {
                Buffer = intoExistingModels;
                FirstItemIndex = firstItemIndex;
                CountToRead = countToRead;
                _Loader = loaderFunction;
                _OnFinished = onFinished;
            }

            // PORTED_RVA: 0x7455fa4
            public void Start()
            {
                _Loader(Buffer, FirstItemIndex, CountToRead, OnFinishedLoadingOperation);
            }

            // PORTED_RVA: 0x7456050
            private void OnFinishedLoadingOperation()
            {
                if (_OnFinished != null)
                    _OnFinished(this);
            }

            // PORTED_RVA: 0x7456084
            public override string ToString()
            {
                return "[" + FirstItemIndex + ", " + LastItemIndexExcl + "): " + CountToRead;
            }
        }

        private readonly BufferredDataSource<T> _DataSource;
        private readonly Loader _Loader;
        private readonly HashSet<LoadingTask> _CurrentlyLoadingTasks = new HashSet<LoadingTask>();
        private Queue<T[]> _BuffersPool = new Queue<T[]>(50);
        private int _ChunkBufferSize;

        // PORTED_RVA: 0x794960c
        // PORTED_RVA: 0x79496a8
        public event Action LoadingSessionStarted;

        // PORTED_RVA: 0x7949744
        // PORTED_RVA: 0x79497f4
        public event Action<LoadingTask> SingleTaskFinished;

        // PORTED_RVA: 0x79498a4
        // PORTED_RVA: 0x7949940
        public event Action LoadingSessionEnded;

        public int Count
        {
            // PORTED_RVA: 0x79499dc
            get { return _DataSource.Count; }
        }

        // PORTED_RVA: 0x7949a00
        // PORTED_RVA: 0x7949a08
        public bool ShowLogs { get; set; }

        public int CurrentlyLoadingTasksCount
        {
            // PORTED_RVA: 0x7949a10
            get { return _CurrentlyLoadingTasks.Count; }
        }

        // PORTED_RVA: 0x7949a34
        public AsyncBufferredDataSource(int count, int chunkBufferSize, Loader loader)
        {
            _Loader = loader;
            _ChunkBufferSize = chunkBufferSize;
            _DataSource = new BufferredDataSource<T>(count, ChunkReader, _ChunkBufferSize, true);
        }

        // PORTED_RVA: 0x7949bc8
        public T GetValue(int index)
        {
            return _DataSource.GetValue(index);
        }

        // PORTED_RVA: 0x7949c8c
        public void ClearAllRunningTasks()
        {
            _CurrentlyLoadingTasks.Clear();
        }

        // PORTED_RVA: 0x7949cb0
        private void ChunkReader(T[] into, int firstItemIndex, int countToRead)
        {
            T[] buffer = GetPooledBuffer();
            LoadingTask task = new LoadingTask(buffer, firstItemIndex, countToRead, _Loader, OnFinishedOneTask);
            StartTask(task);
        }

        // PORTED_RVA: 0x7949db4
        private void StartTask(LoadingTask task)
        {
            if (_CurrentlyLoadingTasks.Count == 0 && LoadingSessionStarted != null)
                LoadingSessionStarted();

            _CurrentlyLoadingTasks.Add(task);

            if (ShowLogs)
                Debug.Log("Starting loading task '" + task + "'. numLoadingTasks now is " + _CurrentlyLoadingTasks.Count);

            task.Start();
        }

        // PORTED_RVA: 0x7949f64
        private void OnFinishedOneTask(LoadingTask task)
        {
            if (!_CurrentlyLoadingTasks.Remove(task))
            {
                if (ShowLogs)
                    Debug.Log("Finished loading task '" + task + "', but the task list was invalidated meanwhile. numLoadingTasks is " + _CurrentlyLoadingTasks.Count);
                return;
            }

            _DataSource.ManuallyUpdateCreatedValues(task.FirstItemIndex, task.Buffer, 0, task.CountToRead);
            _BuffersPool.Enqueue(task.Buffer);

            int remainingTasks = _CurrentlyLoadingTasks.Count;
            if (ShowLogs)
                Debug.Log("Finished loading task '" + task + "'. numLoadingTasks now is " + _CurrentlyLoadingTasks.Count);

            if (SingleTaskFinished != null)
                SingleTaskFinished(task);

            if (remainingTasks == 0 && LoadingSessionEnded != null)
                LoadingSessionEnded();
        }

        // PORTED_RVA: 0x794a250
        private T[] GetPooledBuffer()
        {
            if (_BuffersPool.Count == 0)
                return new T[_ChunkBufferSize];

            return _BuffersPool.Dequeue();
        }
    }
}
