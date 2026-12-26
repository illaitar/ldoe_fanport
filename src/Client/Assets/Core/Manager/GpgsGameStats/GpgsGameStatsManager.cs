// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatsManager
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatsManager : global::System.IDisposable, global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsReporter
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsClient _client;
        private global::Assets.Core.Manager.Gpgs.IGpgsAuthGate _authGate;
        private global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSettings _settings;
        private global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventQueue _queue;
        private global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsUploadPolicy _uploadPolicy;
        private global::System.Func<float> _time;
        private readonly global::System.Collections.Generic.Dictionary<string, int> _sentCounts = new global::System.Collections.Generic.Dictionary<string, int>();
        private global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker[] _trackers = global::System.Array.Empty<global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker>();
        private bool _drainScheduled;

        // PORTED_RVA: 0x5869258
        public global::System.Collections.Generic.IReadOnlyDictionary<string, int> SentCounts => _sentCounts;

        // PORTED_RVA: 0x5869260
        public GpgsGameStatsManager()
        {
        }

        // PORTED_RVA: 0x5869360
        public GpgsGameStatsManager(global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatsClient client, global::Assets.Core.Manager.Gpgs.IGpgsAuthGate authGate, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSettings settings, global::System.Func<float> time)
        {
            _client = client;
            _authGate = authGate;
            _settings = settings;
            _time = time;
            _queue = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventQueue(settings.PendingQueueLimit);
            _uploadPolicy = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsUploadPolicy(settings.UploadIntervalSeconds);
        }

        // PORTED_RVA: 0x586954c
        // PORTED_RVA: 0x588cc20
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            Dispose();
            if (manager?.References?.GpgsGameStatsSettings == null)
            {
                return;
            }

            _manager = manager;
            _settings = manager.References.GpgsGameStatsSettings;
            _client = global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsClientFactory.Create(manager);
            _queue = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventQueue(_settings.PendingQueueLimit);
            _uploadPolicy = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatsUploadPolicy(_settings.UploadIntervalSeconds);
            _time = () => global::UnityEngine.Time.realtimeSinceStartup;
            _authGate = new global::Assets.Core.Manager.Gpgs.GpgsAuthGate(_client);
            if (!_settings.Enabled || manager.References.GpgsGameStatEvents == null)
            {
                return;
            }

            InitTrackers(manager.References.GpgsGameStatEvents);
        }

        // PORTED_RVA: 0x58697dc
        public void Dispose()
        {
            DisposeTrackers();
            _authGate?.Dispose();
            _authGate = null;
            _manager = null;
            _client = null;
            _settings = null;
            _queue = null;
            _uploadPolicy = null;
            _time = null;
            _sentCounts.Clear();
            _drainScheduled = false;
        }

        // PORTED_RVA: 0x5869f8c
        public void Report(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent gameStatEvent)
        {
            if (_settings == null || gameStatEvent == null || !_settings.Enabled || _client == null)
            {
                return;
            }

            if (!_client.IsAuthenticated)
            {
                _queue.Enqueue(gameStatEvent);
                if (_drainScheduled)
                {
                    return;
                }

                _drainScheduled = true;
                _authGate.Run(DrainQueue);
                return;
            }

            if (_drainScheduled)
            {
                DrainQueue();
            }

            Record(gameStatEvent);
        }

        // PORTED_RVA: 0x586a398
        public void RequestUpload()
        {
            if (_settings == null || !_settings.Enabled || _client == null)
            {
                return;
            }

            _client.RequestEventsUpload();
        }

        // PORTED_RVA: 0x586a454
        public void OnApplicationPause(bool pause)
        {
            if (pause && _settings != null && _settings.UploadOnPause)
            {
                RequestUpload();
            }
        }

        // PORTED_RVA: 0x586a470
        public string BuildDebugStatus()
        {
            global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
            stringBuilder.AppendLine(string.Format("[GPGS Game Stats] enabled: {0}", _settings != null && _settings.Enabled));
            stringBuilder.AppendLine("[GPGS Game Stats] client: " + (_client?.Name ?? "null"));
            stringBuilder.AppendLine(string.Format("[GPGS Game Stats] client available: {0}", _client != null && _client.IsAvailable));
            stringBuilder.AppendLine(string.Format("[GPGS Game Stats] authenticated: {0}", _client != null && _client.IsAuthenticated));
            stringBuilder.AppendLine(string.Format("[GPGS Game Stats] queue size: {0}", _queue?.Count ?? 0));
            foreach (global::System.Collections.Generic.KeyValuePair<string, int> pair in _sentCounts)
            {
                stringBuilder.AppendLine(string.Format("[GPGS Game Stats] {0}: sent {1}", pair.Key, pair.Value));
            }

            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x586a1ec
        private void Record(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent gameStatEvent)
        {
            _client.RecordEvent(gameStatEvent);
            _sentCounts.TryGetValue(gameStatEvent.Name, out int count);
            _sentCounts[gameStatEvent.Name] = count + 1;
            if (_uploadPolicy.TryUpload(_time()))
            {
                _client.RequestEventsUpload();
            }
        }

        // PORTED_RVA: 0x586a15c
        private void DrainQueue()
        {
            _drainScheduled = false;
            _queue.DrainTo(Record);
        }

        // PORTED_RVA: 0x5869928
        private void InitTrackers(global::System.Collections.Generic.IReadOnlyDictionary<string, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription> descriptions)
        {
            global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker[] trackers = new global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker[descriptions.Count];
            int index = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription> pair in descriptions)
            {
                trackers[index++] = pair.Value.Source.CreateTracker(pair.Value);
            }

            _trackers = trackers;
            for (int i = 0; i < _trackers.Length; i++)
            {
                _trackers[i].Init(_manager, this);
            }
        }

        // PORTED_RVA: 0x5869e34
        private void DisposeTrackers()
        {
            for (int i = 0; i < _trackers.Length; i++)
            {
                _trackers[i].Dispose();
            }

            _trackers = global::System.Array.Empty<global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker>();
        }
    }
}
