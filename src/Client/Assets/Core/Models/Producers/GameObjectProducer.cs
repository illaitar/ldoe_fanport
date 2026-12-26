// PORTED_CLASS: Assets.Core.Models.Producers.GameObjectProducer
using Assets.Core.Manager;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace Assets.Core.Models.Producers
{
    [AddComponentMenu("Producer/Producer Lifecycle")]
    public sealed class GameObjectProducer : MonoBehaviour
    {
        [SerializeField]
        private string _producerId;

        [SerializeField]
        private GameObjectProducerStartMode _startMode;

        private ProducerManager _manager;
        private ProducerScope _scope;
        private ProducerHandle _handle;
        private bool _startRequested;

        // PORTED_RVA: 0x5c80238
        public string ProducerId => _producerId;

        // PORTED_RVA: 0x5c80240
        public GameObjectProducerStartMode StartMode => _startMode;

        // PORTED_RVA: 0x5c80248
        // PORTED_RVA: 0x5c80250
        public GameObjectProducerState State { get; private set; }

        // PORTED_RVA: 0x5c80258
        public ProducerHandle Handle => _handle;

        // PORTED_RVA: 0x5c80260
        public ProducerScope Scope => _scope;

        // PORTED_RVA: 0x5c80268
        // PORTED_RVA: 0x5c80270
        public string LastFailure { get; private set; }

        // PORTED_RVA: 0x5c80278
        public bool IsRunning => _manager != null && _manager.IsAlive(_handle);

        // PORTED_RVA: 0x5c80294
        private void OnEnable()
        {
            if (Application.isPlaying && _startMode == GameObjectProducerStartMode.OnEnable)
            {
                StartProducer();
            }
        }

        // PORTED_RVA: 0x5c8040c
        private void Update()
        {
            if (_startRequested)
            {
                TryStart();
                return;
            }

            if (State == GameObjectProducerState.Running && (_manager == null || !_manager.IsAlive(_handle)))
            {
                ReleaseRuntimeState();
                State = GameObjectProducerState.Stopped;
            }
        }

        // PORTED_RVA: 0x5c807b4
        private void OnDisable()
        {
            if (Application.isPlaying)
            {
                StopProducer();
                State = GameObjectProducerState.Inactive;
            }
        }

        // PORTED_RVA: 0x5c80874
        private void OnDestroy()
        {
            if (Application.isPlaying)
            {
                StopProducer();
            }
        }

        // PORTED_RVA: 0x5c80308
        public bool StartProducer()
        {
            if (!Application.isPlaying || !isActiveAndEnabled)
            {
                State = GameObjectProducerState.Inactive;
                return false;
            }

            if (string.IsNullOrWhiteSpace(_producerId))
            {
                LastFailure = "Продюсер не выбран";
                State = GameObjectProducerState.Failed;
                return false;
            }

            if (_manager != null && _manager.IsAlive(_handle))
            {
                return true;
            }

            _startRequested = true;
            LastFailure = null;
            return TryStart();
        }

        // PORTED_RVA: 0x5c80820
        public void StopProducer()
        {
            _startRequested = false;
            if (_scope != null)
            {
                _scope.End();
                ReleaseRuntimeState();
                State = GameObjectProducerState.Stopped;
            }
            else
            {
                GameObjectProducerState prevState = State;
                ReleaseRuntimeState();
                if (prevState == GameObjectProducerState.WaitingForManager)
                {
                    State = GameObjectProducerState.Stopped;
                }
            }
        }

        // PORTED_RVA: 0x5c808e0
        public bool RestartProducer()
        {
            StopProducer();
            return StartProducer();
        }

        // PORTED_RVA: 0x5c80464
        private bool TryStart()
        {
            ProducerService service = GameManager.Instance?.ProducerService;
            ProducerManager manager = service?.Manager;
            ProducerScope rootScope = service?.Scopes?.Root;
            if (manager == null || rootScope == null)
            {
                State = GameObjectProducerState.WaitingForManager;
                return false;
            }

            ProducerScope childScope = rootScope.CreateChild(this);
            if (childScope == null)
            {
                State = GameObjectProducerState.WaitingForManager;
                return false;
            }

            _manager = manager;
            _startRequested = false;
            _scope = childScope;
            Subscribe();

            try
            {
                ProducerStartResult result = _manager.StartWithResult(_producerId, _scope);
                if (result.CompletedSynchronously)
                {
                    ProducerOutcomeEvent outcome = result.SynchronousOutcome.Value;
                    ApplyOutcome(outcome);
                    ReleaseRuntimeState();
                    return outcome.Outcome == ProducerOutcome.Completed;
                }

                if (!result.HasHandle)
                {
                    LastFailure = result.Failure?.ToString() ?? "Продюсер не смог запуститься";
                    State = GameObjectProducerState.Failed;
                    _scope.End();
                    ReleaseRuntimeState();
                    return false;
                }

                State = GameObjectProducerState.Running;
                _handle = result.Handle;
                return true;
            }
            catch
            {
                ReleaseRuntimeState();
                throw;
            }
        }

        // PORTED_RVA: 0x5c808f8
        private void Subscribe()
        {
            _manager.OnCompleted += OnOutcome;
            _manager.OnStopped += OnOutcome;
            _manager.OnFailed += OnOutcome;
        }

        // PORTED_RVA: 0x5c80ab4
        private void Unsubscribe()
        {
            if (_manager == null)
            {
                return;
            }

            _manager.OnCompleted -= OnOutcome;
            _manager.OnStopped -= OnOutcome;
            _manager.OnFailed -= OnOutcome;
        }

        // PORTED_RVA: 0x5c80bbc
        private void OnOutcome(ProducerOutcomeEvent outcomeEvent)
        {
            if (outcomeEvent.Handle != _handle)
            {
                return;
            }

            ApplyOutcome(outcomeEvent);
            ReleaseRuntimeState();
        }

        // PORTED_RVA: 0x5c809f0
        private void ApplyOutcome(ProducerOutcomeEvent outcomeEvent)
        {
            LastFailure = outcomeEvent.Failure.HasValue ? outcomeEvent.Failure.Value.ToString() : null;
            State = outcomeEvent.Outcome switch
            {
                ProducerOutcome.Completed => GameObjectProducerState.Completed,
                ProducerOutcome.Failed => GameObjectProducerState.Failed,
                _ => GameObjectProducerState.Stopped,
            };
        }

        // PORTED_RVA: 0x5c8077c
        private void ReleaseRuntimeState()
        {
            Unsubscribe();
            _manager = null;
            _scope = null;
            _handle = default;
        }

        // PORTED_RVA: 0x5c80c24
        public GameObjectProducer()
        {
        }
    }
}
