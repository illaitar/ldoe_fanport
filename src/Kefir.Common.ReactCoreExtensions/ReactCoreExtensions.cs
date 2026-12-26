// PORTED_CLASS: Common.ReactCoreExtensions.ICollectionUnitModels`1
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.IAsyncDispose
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.IAsyncDisposeModel
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.IDisposeModel
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.IAwaitComponent
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.AwaitComponent
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.AwaitComponentCollection
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.AsyncDisposeModelAwaiter
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.AwaiterExtensions
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.Property.PropertyAwaitModel`1
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.Property.PropertyAwaitExtensions
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.Property.AwaitComponentPropertyExtensions
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.Trigger.TriggerAwaitModel
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.Trigger.TriggerAwaitExtension
// PORTED_CLASS: Common.ReactCoreExtensions.Awaiters.Trigger.AwaitComponentTriggerExtensions
// PORTED_CLASS: Common.ReactCoreExtensions.Controllers.ControllersCollection
// PORTED_CLASS: Common.ReactCoreExtensions.Controllers.ControllersGroupController
// PORTED_CLASS: Common.ReactCoreExtensions.Controllers.DictionaryControllersCollection`1
// PORTED_CLASS: Common.ReactCoreExtensions.Controllers.DictionaryGroupController`1
// PORTED_CLASS: Common.ReactCoreExtensions.EventCollections.EventList`1
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Common.ReactCore;

namespace Common.ReactCoreExtensions
{
    public interface ICollectionUnitModels<T> : IEnumerable<T>, IEnumerable
    {
        ITrigger<T> Added { get; }

        ITrigger<T> Removed { get; }
    }
}

namespace Common.ReactCoreExtensions.Awaiters
{
    public interface IAsyncDispose
    {
        event Action Disposed;

        bool IsCompleted { get; }

        void Dispose();
    }

    public interface IAsyncDisposeModel : IAsyncDispose
    {
        event Action Completed;
    }

    public interface IDisposeModel : IAsyncDisposeModel, IAsyncDispose
    {
    }

    public interface IAwaitComponent
    {
        IDisposeModel Create(IDisposeModel waiter);
    }

    public class AwaitComponent : IAwaitComponent
    {
        private IAsyncDispose _waiter;
        private bool _isDestroyed;

        // PORTED_RVA: 0x88aafd4
        public AwaitComponent()
        {
        }

        // PORTED_RVA: 0x88aadc8
        public bool IsAwaiting => _waiter != null && !_waiter.IsCompleted;

        // PORTED_RVA: 0x88aae7c
        public void Dispose()
        {
            _waiter?.Dispose();
            _waiter = null;
        }

        // PORTED_RVA: 0x88aaf2c
        public IDisposeModel Create(IDisposeModel waiter)
        {
            if (_isDestroyed)
            {
                throw new Exception("Awaiting destroyed awaiter");
            }

            if (IsAwaiting)
            {
                throw new Exception("waiter is started when previous is not completed");
            }

            _waiter = waiter;
            return waiter;
        }
    }

    public class AwaitComponentCollection
    {
        private readonly List<AwaitComponent> _waiters = new List<AwaitComponent>();

        // PORTED_RVA: 0x88ab280
        public AwaitComponentCollection()
        {
        }

        // PORTED_RVA: 0x88aafdc
        public AwaitComponent Add()
        {
            AwaitComponent waiter = new AwaitComponent();
            _waiters.Add(waiter);
            return waiter;
        }

        // PORTED_RVA: 0x88ab0b0
        public void Remove(AwaitComponent waiter)
        {
            waiter.Dispose();
            _waiters.Remove(waiter);
        }

        // PORTED_RVA: 0x88ab114
        public void Dispose()
        {
            foreach (AwaitComponent waiter in _waiters)
            {
                waiter.Dispose();
            }

            _waiters.Clear();
        }
    }

    public class AsyncDisposeModelAwaiter : INotifyCompletion
    {
        private Action _continuation;
        private readonly IAsyncDisposeModel _asyncOperation;

        // PORTED_RVA: 0x88aa7c8
        public bool IsCompleted => _asyncOperation.IsCompleted;

        // PORTED_RVA: 0x88aa86c
        public AsyncDisposeModelAwaiter(IAsyncDisposeModel asyncOperation)
        {
            _asyncOperation = asyncOperation;
            if (!IsCompleted)
            {
                _asyncOperation.Completed += OnCompleted;
                _asyncOperation.Disposed += OnDisposed;
            }
        }

        // PORTED_RVA: 0x88aaa40
        private void OnDisposed()
        {
            _asyncOperation.Completed -= OnCompleted;
            _asyncOperation.Disposed -= OnDisposed;
            _continuation = null;
        }

        // PORTED_RVA: 0x88aabf0
        private void OnCompleted()
        {
            _asyncOperation.Completed -= OnCompleted;
            _asyncOperation.Disposed -= OnDisposed;
            _continuation?.Invoke();
        }

        // PORTED_RVA: 0x88aadb8
        public void OnCompleted(Action continuation)
        {
            _continuation = continuation;
        }

        // PORTED_RVA: 0x88aadc0
        public IAsyncDisposeModel GetResult()
        {
            return _asyncOperation;
        }
    }

    public static class AwaiterExtensions
    {
        // PORTED_RVA: 0x88ab308
        public static AsyncDisposeModelAwaiter GetAwaiter(this IAsyncDisposeModel asyncModel)
        {
            return new AsyncDisposeModelAwaiter(asyncModel);
        }
    }
}

namespace Common.ReactCoreExtensions.Awaiters.Property
{
    public class PropertyAwaitModel<T> : IDisposeModel, IAsyncDisposeModel, IAsyncDispose
    {
        // PORTED_RVA: 0x77436a4
        // PORTED_RVA: 0x7743740
        public event Action Completed;

        // PORTED_RVA: 0x77437dc
        // PORTED_RVA: 0x7743878
        public event Action Disposed;

        // PORTED_RVA: 0x7743914
        // PORTED_RVA: 0x774391c
        public bool IsCompleted { get; private set; }

        private readonly IProperty<T> _property;
        private readonly Func<T, bool> _conditionFunc;

        // PORTED_RVA: 0x7743924
        // PORTED_RVA: 0x69b4588
        // PORTED_RVA: 0x69b4590
        public PropertyAwaitModel(IProperty<T> property, T targetValue)
            : this(property, value => EqualityComparer<T>.Default.Equals(value, targetValue))
        {
        }

        // PORTED_RVA: 0x77439f4
        public PropertyAwaitModel(IProperty<T> property, Func<T, bool> conditionFunc)
        {
            _property = property;
            _conditionFunc = conditionFunc;
            if (_conditionFunc(_property.Value))
            {
                IsCompleted = true;
                return;
            }

            _property.Changed += OnPropertyChanged;
        }

        // PORTED_RVA: 0x7743bb8
        private void OnPropertyChanged(T old, T value)
        {
            if (_conditionFunc(value))
            {
                _property.Changed -= OnPropertyChanged;
                IsCompleted = true;
                Completed?.Invoke();
            }
        }

        // PORTED_RVA: 0x7743cf4
        public void Dispose()
        {
            _property.Changed -= OnPropertyChanged;
            Disposed?.Invoke();
        }
    }

    public static class PropertyAwaitExtensions
    {
        // PORTED_RVA: 0x67a5154
        public static IDisposeModel CreateAwaitModel<T>(this IProperty<T> property, T value)
        {
            return new PropertyAwaitModel<T>(property, value);
        }
    }

    public static class AwaitComponentPropertyExtensions
    {
        // PORTED_RVA: 0x88aba34
        public static IDisposeModel WaitForFalse(this IAwaitComponent awaitComponent, IProperty<bool> property)
        {
            return awaitComponent.Create(property.CreateAwaitModel(false));
        }
    }
}

namespace Common.ReactCoreExtensions.Awaiters.Trigger
{
    public class TriggerAwaitModel : IDisposeModel, IAsyncDisposeModel, IAsyncDispose
    {
        // PORTED_RVA: 0x88ab574
        // PORTED_RVA: 0x88ab610
        public event Action Completed;

        // PORTED_RVA: 0x88ab6ac
        // PORTED_RVA: 0x88ab748
        public event Action Disposed;

        // PORTED_RVA: 0x88ab7e4
        // PORTED_RVA: 0x88ab7ec
        public bool IsCompleted { get; private set; }

        private readonly ITrigger _trigger;

        // PORTED_RVA: 0x88ab468
        public TriggerAwaitModel(ITrigger trigger)
        {
            _trigger = trigger;
            _trigger.OnCall += OnTriggerCall;
        }

        // PORTED_RVA: 0x88ab7f4
        private void OnTriggerCall()
        {
            _trigger.OnCall -= OnTriggerCall;
            IsCompleted = true;
            Completed?.Invoke();
        }

        // PORTED_RVA: 0x88ab918
        public void Dispose()
        {
            _trigger.OnCall -= OnTriggerCall;
            Disposed?.Invoke();
        }
    }

    public static class TriggerAwaitExtension
    {
        // PORTED_RVA: 0x88ab410
        public static IDisposeModel CreateAwaitModel(this ITrigger trigger)
        {
            return new TriggerAwaitModel(trigger);
        }
    }

    public static class AwaitComponentTriggerExtensions
    {
        // PORTED_RVA: 0x88ab360
        public static IDisposeModel WaitForTrigger(this IAwaitComponent component, ITrigger trigger)
        {
            return component.Create(trigger.CreateAwaitModel());
        }
    }
}

namespace Common.ReactCoreExtensions.Controllers
{
    public class ControllersCollection : IController
    {
        private readonly List<IController> _controllers = new List<IController>();
        private bool _isActivating;

        // PORTED_RVA: 0x88aa66c
        public ControllersCollection()
        {
        }

        // PORTED_RVA: 0x88a9e38
        public void Create(IEnumerable<IController> controllers)
        {
            if (_controllers.Count > 0)
            {
                throw new Exception("Method called when controllers is not empty");
            }

            foreach (IController controller in controllers)
            {
                _controllers.Add(controller);
            }
        }

        // PORTED_RVA: 0x88aa1b4
        public void Activate()
        {
            _isActivating = true;
            foreach (IController controller in _controllers)
            {
                controller.Activate();
            }

            _isActivating = false;
        }

        // PORTED_RVA: 0x88aa360
        public void Deactivate()
        {
            foreach (IController controller in _controllers)
            {
                controller.Deactivate();
            }
        }

        // PORTED_RVA: 0x88aa4fc
        public void Clear()
        {
            if (_isActivating)
            {
                if (_controllers.Count > 0)
                {
                    throw new Exception(string.Format(
                        "Call clear while activating type : {0}",
                        _controllers[0].GetType()));
                }

                throw new Exception("Call clear while activating");
            }

            _controllers.Clear();
        }
    }

    public abstract class ControllersGroupController : IController
    {
        private readonly ControllersCollection _controllers = new ControllersCollection();

        // PORTED_RVA: 0x88aa760
        protected ControllersGroupController()
        {
        }

        protected abstract IEnumerable<IController> CreateControllers();

        // PORTED_RVA: 0x88aa71c
        public void Activate()
        {
            _controllers.Create(CreateControllers());
            _controllers.Activate();
        }

        // PORTED_RVA: 0x88aa6f4
        public void Deactivate()
        {
            _controllers.Deactivate();
            _controllers.Clear();
        }
    }

    public class DictionaryControllersCollection<T>
    {
        private readonly Dictionary<T, IController> _controllers = new Dictionary<T, IController>();

        // PORTED_RVA: 0x82cb1b8
        public DictionaryControllersCollection()
        {
        }

        // PORTED_RVA: 0x82ca9d0
        public void Create(IEnumerable<(T, IController)> controllers)
        {
            foreach ((T key, IController controller) in controllers)
            {
                _controllers.Add(key, controller);
            }
        }

        // PORTED_RVA: 0x82cad98
        public void Add(T key, IController controller)
        {
            _controllers.Add(key, controller);
            controller.Activate();
        }

        // PORTED_RVA: 0x82cacb0
        public void Remove(T key)
        {
            _controllers[key].Deactivate();
            _controllers.Remove(key);
        }

        // PORTED_RVA: 0x82cae6c
        public void Activate()
        {
            foreach (IController controller in _controllers.Values)
            {
                controller.Activate();
            }
        }

        // PORTED_RVA: 0x82cb004
        public void Deactivate()
        {
            foreach (IController controller in _controllers.Values)
            {
                controller.Deactivate();
            }
        }

        // PORTED_RVA: 0x82cb198
        public void Clear()
        {
            _controllers.Clear();
        }
    }

    public abstract class DictionaryGroupController<TUnitModel> : IController
    {
        private readonly ICollectionUnitModels<TUnitModel> _models;
        private readonly DictionaryControllersCollection<TUnitModel> _controllersCollection =
            new DictionaryControllersCollection<TUnitModel>();

        // PORTED_RVA: 0x82d0e24
        protected DictionaryGroupController(ICollectionUnitModels<TUnitModel> models)
        {
            _models = models;
        }

        protected abstract IController CreateController(TUnitModel unitModel, bool isNew);

        // PORTED_RVA: 0x82d11a4
        public void Activate()
        {
            _models.Added.OnCall += OnAdded;
            _models.Removed.OnCall += OnRemoved;
            _controllersCollection.Create(CreateControllers());
            _controllersCollection.Activate();
        }

        // PORTED_RVA: 0x82d0eac
        public void Deactivate()
        {
            _models.Added.OnCall -= OnAdded;
            _models.Removed.OnCall -= OnRemoved;
            _controllersCollection.Deactivate();
            _controllersCollection.Clear();
        }

        // PORTED_RVA: 0x82d14b0
        private void OnAdded(TUnitModel unitModel)
        {
            _controllersCollection.Add(unitModel, CreateController(unitModel, true));
        }

        // PORTED_RVA: 0x82d1500
        private void OnRemoved(TUnitModel unitModel)
        {
            _controllersCollection.Remove(unitModel);
        }

        // PORTED_RVA: 0x82d1520
        // PORTED_RVA: 0x7532400
        // PORTED_RVA: 0x7532434
        // PORTED_RVA: 0x7532450
        // PORTED_RVA: 0x7532774
        // PORTED_RVA: 0x7532824
        // PORTED_RVA: 0x7532830
        // PORTED_RVA: 0x7532864
        // PORTED_RVA: 0x7532894
        // PORTED_RVA: 0x753292c
        private IEnumerable<(TUnitModel, IController)> CreateControllers()
        {
            foreach (TUnitModel model in _models)
            {
                yield return (model, CreateController(model, false));
            }
        }
    }
}

namespace Common.ReactCoreExtensions.EventCollections
{
    public class EventList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, ICollectionUnitModels<T>
    {
        private readonly Trigger _cleared = new Trigger();
        private readonly Trigger<T> _removed = new Trigger<T>();
        private readonly Trigger<T> _added = new Trigger<T>();
        private readonly List<T> _data;

        // PORTED_RVA: 0x6b405d8
        public ITrigger<T> Added => _added;

        // PORTED_RVA: 0x6b405d0
        public ITrigger<T> Removed => _removed;

        // PORTED_RVA: 0x6b405e0
        public int Count => _data.Count;

        // PORTED_RVA: 0x6b405f8
        public bool IsReadOnly => false;

        // PORTED_RVA: 0x6b40890
        // PORTED_RVA: 0x6b408b0
        public T this[int index]
        {
            get => _data[index];
            set => _data[index] = value;
        }

        // PORTED_RVA: 0x6b40600
        public EventList()
        {
            _data = new List<T>();
        }

        // PORTED_RVA: 0x6b40744
        public EventList(int count)
        {
            _data = new List<T>(count);
        }

        // PORTED_RVA: 0x6b408d0
        public void Add(T value)
        {
            _data.Add(value);
            _added.Call(value);
        }

        // PORTED_RVA: 0x6b40978
        public bool Remove(T value)
        {
            bool removed = _data.Remove(value);
            _removed.Call(value);
            return removed;
        }

        // PORTED_RVA: 0x6b409dc
        public void RemoveAt(int index)
        {
            T item = _data[index];
            _data.RemoveAt(index);
            _removed.Call(item);
        }

        // PORTED_RVA: 0x6b40a5c
        public void Clear()
        {
            _data.Clear();
            _cleared.Call();
        }

        // PORTED_RVA: 0x6b40aa8
        public void CopyTo(T[] array, int arrayIndex)
        {
            _data.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x6b40ac8
        public int IndexOf(T item)
        {
            return _data.IndexOf(item);
        }

        // PORTED_RVA: 0x6b40ae8
        public void Insert(int index, T item)
        {
            _data.Insert(index, item);
        }

        // PORTED_RVA: 0x6b40b08
        public bool Contains(T item)
        {
            return _data.Contains(item);
        }

        // PORTED_RVA: 0x6b40b28
        public IEnumerator<T> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x6b40b84
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _data.GetEnumerator();
        }
    }
}
