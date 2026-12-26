// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementsManager
using System;
using System.Collections.Generic;
using System.Text;
using Assets.Core.Manager.Gpgs;

namespace Assets.Core.Manager.GpgsAchievements
{
    public sealed class GpgsAchievementsManager : IDisposable
    {
        private GameManager _manager;
        private GpgsAchievementsProgressStore _store;
        private IGpgsAchievementsClient _client;
        private GpgsAchievementDescription[] _achievements = Array.Empty<GpgsAchievementDescription>();
        private string[] _achievementIds = Array.Empty<string>();
        private IGpgsAchievementProgressTracker[] _trackers = Array.Empty<IGpgsAchievementProgressTracker>();
        private IReadOnlyDictionary<string, GpgsAchievementDescription> _achievementsById;
        private IGpgsAuthGate _authGate;
        private int _progressVersion;
        private bool _suppressTrackerFlush;

        // PORTED_RVA: 0x588eff8
        // PORTED_RVA: 0x588f000
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x588f008
        public IReadOnlyList<GpgsAchievementDescription> Achievements => _achievements;

        // PORTED_RVA: 0x588f010
        public IReadOnlyList<string> AchievementIds => _achievementIds;

        // PORTED_RVA: 0x5891eb8
        public GpgsAchievementsManager()
        {
        }

        // PORTED_RVA: 0x588f018
        public void Init(GameManager manager)
        {
            Dispose();
            if (manager == null
                || manager.Player == null
                || manager.Player.PlayerStorages == null
                || manager.References == null
                || manager.References.GpgsAchievements == null)
            {
                return;
            }
            _manager = manager;
            _store = new GpgsAchievementsProgressStore(manager.Player.PlayerStorages.GetModel(GpgsAchievementsProgressStore.StorageId));
            _client = GpgsAchievementsClientFactory.Create(manager);
            InitAchievementCache(manager.References.GpgsAchievements);
            IsInitialized = true;
            InitTrackers();
            FlushNowOrWhenGpgsAuthenticated();
        }

        // PORTED_RVA: 0x588f180
        public void Dispose()
        {
            _progressVersion++;
            DisposeTrackers();
            _authGate?.Dispose();
            _authGate = null;
            _manager = null;
            _store = null;
            _client = null;
            _achievements = Array.Empty<GpgsAchievementDescription>();
            _achievementIds = Array.Empty<string>();
            _achievementsById = null;
            IsInitialized = false;
            _suppressTrackerFlush = false;
        }

        // PORTED_RVA: 0x588fda0
        public bool AddProgress(string achievementId, int amount, bool verbose = false, bool forceReport = false)
        {
            if (!CanChangeProgress())
            {
                return false;
            }
            if (!TryGetAchievement(achievementId, out GpgsAchievementDescription achievement))
            {
                return false;
            }
            return AddProgressInternal(achievement, amount, verbose, forceReport);
        }

        // PORTED_RVA: 0x588ffac
        internal bool AddProgress(GpgsAchievementDescription achievement, int amount)
        {
            return CanChangeProgress() && AddProgressInternal(achievement, amount, false);
        }

        // PORTED_RVA: 0x588ffd0
        public bool SetProgressAtLeast(string achievementId, int progress, bool verbose = false, bool forceReport = false)
        {
            if (!CanChangeProgress())
            {
                return false;
            }
            if (!TryGetAchievement(achievementId, out GpgsAchievementDescription achievement))
            {
                return false;
            }
            return SetProgressAtLeastInternal(achievement, progress, verbose, forceReport);
        }

        // PORTED_RVA: 0x58900d0
        internal bool SetProgressAtLeast(GpgsAchievementDescription achievement, int progress)
        {
            return CanChangeProgress() && SetProgressAtLeastInternal(achievement, progress, false);
        }

        // PORTED_RVA: 0x58900f4
        public void ResetLocalProgress()
        {
            if (!CanChangeProgress())
            {
                return;
            }
            _progressVersion++;
            _store.Reset();
            RefreshTrackers();
        }

        // PORTED_RVA: 0x58904cc
        public void Flush(bool verbose = false, bool force = false)
        {
            GpgsAchievementsProgressStore store = _store;
            IGpgsAchievementsClient client = _client;
            if (store == null || client == null || !client.IsAuthenticated)
            {
                return;
            }
            for (int i = 0; i < _achievements.Length; i++)
            {
                TryReportAchievement(store, client, _achievements[i], verbose, force);
            }
        }

        // PORTED_RVA: 0x5890690
        public void ShowAchievementsUI()
        {
            _client?.ShowAchievementsUI();
        }

        // PORTED_RVA: 0x589073c
        public GpgsAchievementsDebugStatus GetDebugStatus()
        {
            return new GpgsAchievementsDebugStatus(
                IsInitialized,
                _client?.Name ?? "null",
                _client != null && _client.IsAvailable,
                _client != null && _client.IsAuthenticated);
        }

        // PORTED_RVA: 0x5890978
        public IReadOnlyList<GpgsAchievementDebugInfo> BuildDebugInfos()
        {
            GpgsAchievementsProgressStore store = _store;
            GpgsAchievementDebugInfo[] infos = new GpgsAchievementDebugInfo[_achievements.Length];
            for (int i = 0; i < _achievements.Length; i++)
            {
                GpgsAchievementDescription achievement = _achievements[i];
                int progress = GetProgress(achievement, store);
                int steps = GetSteps(progress, achievement.Target);
                int reportedSteps = store != null ? store.GetReportedSteps(achievement.Id) : 0;
                infos[i] = new GpgsAchievementDebugInfo(
                    achievement.Id,
                    achievement.GpgsId,
                    achievement.GpgsType,
                    achievement.Target,
                    progress,
                    steps,
                    reportedSteps,
                    achievement.Progress.Type,
                    achievement.Progress.Retroactive);
            }
            return infos;
        }

        // PORTED_RVA: 0x5890cc8
        public string BuildDebugStatus()
        {
            GpgsAchievementsDebugStatus status = GetDebugStatus();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("initialized: {0}", status.IsInitialized));
            sb.AppendLine("client: " + status.ClientName);
            sb.AppendLine(string.Format("client available: {0}", status.IsClientAvailable));
            sb.AppendLine(string.Format("authenticated: {0}", status.IsAuthenticated));
            foreach (GpgsAchievementDebugInfo info in BuildDebugInfos())
            {
                string retroactive = info.Retroactive ? ", retroactive" : string.Empty;
                string gpgsIdStatus = info.HasGpgsId ? "GPGS id" : "no GPGS id";
                sb.AppendLine(string.Format(
                    "{0}: {1}/{2}, reported {3}, {4}, {5}, {6}{7}",
                    info.Id,
                    info.Steps,
                    info.Target,
                    info.ReportedSteps,
                    gpgsIdStatus,
                    info.GpgsType,
                    info.ProgressType,
                    retroactive));
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x588fa98
        // PORTED_RVA: 0x5892054
        private void FlushNowOrWhenGpgsAuthenticated()
        {
            _authGate?.Dispose();
            _authGate = new GpgsAuthGate(_client);
            _authGate.Run(() => Flush(false, true));
        }

        // PORTED_RVA: 0x588f7e8
        private void InitTrackers()
        {
            IGpgsAchievementProgressTracker[] trackers = new IGpgsAchievementProgressTracker[_achievements.Length];
            for (int i = 0; i < _achievements.Length; i++)
            {
                GpgsAchievementDescription achievement = _achievements[i];
                trackers[i] = achievement.Progress.CreateTracker(achievement);
            }
            _trackers = trackers;
            _suppressTrackerFlush = true;
            for (int i = 0; i < _trackers.Length; i++)
            {
                _trackers[i].Init(_manager);
            }
            _suppressTrackerFlush = false;
        }

        // PORTED_RVA: 0x5890324
        private void RefreshTrackers()
        {
            _suppressTrackerFlush = true;
            for (int i = 0; i < _trackers.Length; i++)
            {
                IGpgsAchievementProgressTracker tracker = _trackers[i];
                if (tracker.IsRetroactive)
                {
                    tracker.Refresh();
                }
            }
            _suppressTrackerFlush = false;
        }

        // PORTED_RVA: 0x588fc48
        private void DisposeTrackers()
        {
            for (int i = 0; i < _trackers.Length; i++)
            {
                _trackers[i].Dispose();
            }
            _trackers = Array.Empty<IGpgsAchievementProgressTracker>();
        }

        // PORTED_RVA: 0x588f3b8
        private void InitAchievementCache(IReadOnlyDictionary<string, GpgsAchievementDescription> achievementsById)
        {
            GpgsAchievementDescription[] achievements = new GpgsAchievementDescription[achievementsById.Count];
            string[] achievementIds = new string[achievementsById.Count];
            int index = 0;
            foreach (KeyValuePair<string, GpgsAchievementDescription> pair in achievementsById)
            {
                GpgsAchievementDescription value = pair.Value;
                achievements[index] = value;
                achievementIds[index] = value.Id;
                index++;
            }
            _achievements = achievements;
            _achievementIds = achievementIds;
            _achievementsById = achievementsById;
        }

        // PORTED_RVA: 0x588ff20
        private bool AddProgressInternal(GpgsAchievementDescription achievement, int amount, bool verbose, bool forceReport = false)
        {
            if (achievement == null)
            {
                return false;
            }
            int previousProgress = _store.GetProgress(achievement.Id);
            if (!_store.AddProgress(achievement.Id, amount, achievement.Target))
            {
                return false;
            }
            CompleteProgressChange(achievement, previousProgress, verbose, forceReport);
            return true;
        }

        // PORTED_RVA: 0x5890044
        private bool SetProgressAtLeastInternal(GpgsAchievementDescription achievement, int progress, bool verbose, bool forceReport = false)
        {
            if (achievement == null)
            {
                return false;
            }
            int previousProgress = _store.GetProgress(achievement.Id);
            if (!_store.SetProgressAtLeast(achievement.Id, progress, achievement.Target))
            {
                return false;
            }
            CompleteProgressChange(achievement, previousProgress, verbose, forceReport);
            return true;
        }

        // PORTED_RVA: 0x5891628
        private void CompleteProgressChange(GpgsAchievementDescription achievement, int previousProgress, bool verbose, bool forceReport)
        {
            int progress = _store.GetProgress(achievement.Id);
            TryCompleteAchievement(achievement, previousProgress, progress);
            if (_suppressTrackerFlush)
            {
                return;
            }
            ReportProgress(achievement, forceReport);
        }

        // PORTED_RVA: 0x5891774
        private void TryCompleteAchievement(GpgsAchievementDescription achievement, int previousProgress, int progress)
        {
            if (achievement == null || achievement.Target <= 0 || progress < achievement.Target || previousProgress >= achievement.Target)
            {
                return;
            }
            OnAchievementCompletedLocally(achievement);
        }

        // PORTED_RVA: 0x5891884
        private void OnAchievementCompletedLocally(GpgsAchievementDescription achievement)
        {
            _manager?.AnalyticsManager?.CustomTrack(true, true, "google_achivment", "complete", achievement.Id, 1, "", null);
            TryShowDevAchievementNotification(achievement);
        }

        // PORTED_RVA: 0x589179c
        private void ReportProgress(GpgsAchievementDescription achievement, bool force)
        {
            GpgsAchievementsProgressStore store = _store;
            IGpgsAchievementsClient client = _client;
            if (store == null || client == null || !client.IsAuthenticated)
            {
                return;
            }
            TryReportAchievement(store, client, achievement, false, force);
        }

        // PORTED_RVA: 0x5891934
        private void TryShowDevAchievementNotification(GpgsAchievementDescription achievement)
        {
        }

        // PORTED_RVA: 0x58905ec
        private bool TryReportAchievement(GpgsAchievementsProgressStore store, IGpgsAchievementsClient client, GpgsAchievementDescription achievement, bool verbose, bool force)
        {
            if (!achievement.HasGpgsId)
            {
                return false;
            }
            if (achievement.ReportType == GpgsAchievementReportType.Incremental)
            {
                return TryReportIncrementalAchievement(store, client, achievement, force);
            }
            if (achievement.ReportType == GpgsAchievementReportType.Standard)
            {
                return TryReportStandardAchievement(store, client, achievement, force);
            }
            return false;
        }

        // PORTED_RVA: 0x5891938
        // PORTED_RVA: 0x5891d50
        // PORTED_RVA: 0x5892060
        private bool TryReportStandardAchievement(GpgsAchievementsProgressStore store, IGpgsAchievementsClient client, GpgsAchievementDescription achievement, bool force)
        {
            int steps = GetSteps(GetProgress(achievement, store), achievement.Target);
            if (steps < achievement.Target)
            {
                return false;
            }
            int reportedSteps = store.GetReportedSteps(achievement.Id);
            if (!force && reportedSteps >= achievement.Target)
            {
                return false;
            }
            int progressVersion = _progressVersion;
            client.Unlock(achievement.GpgsId, success => OnReportComplete(store, progressVersion, achievement, achievement.Target, success));
            return true;
        }

        // PORTED_RVA: 0x5891b30
        // PORTED_RVA: 0x5891d58
        // PORTED_RVA: 0x5892098
        private bool TryReportIncrementalAchievement(GpgsAchievementsProgressStore store, IGpgsAchievementsClient client, GpgsAchievementDescription achievement, bool force)
        {
            int steps = GetSteps(GetProgress(achievement, store), achievement.Target);
            if (steps <= 0)
            {
                return false;
            }
            int reportedSteps = store.GetReportedSteps(achievement.Id);
            if (!force)
            {
                if (steps <= reportedSteps)
                {
                    return false;
                }
                if (steps < achievement.Target && steps - reportedSteps < achievement.ReportInterval)
                {
                    return false;
                }
            }
            int progressVersion = _progressVersion;
            client.SetStepsAtLeast(achievement.GpgsId, steps, success => OnReportComplete(store, progressVersion, achievement, steps, success));
            return true;
        }

        // PORTED_RVA: 0x5891d60
        private void OnReportComplete(GpgsAchievementsProgressStore store, int progressVersion, GpgsAchievementDescription achievement, int steps, bool success)
        {
            if (store == null || !success || _store != store || _progressVersion != progressVersion)
            {
                return;
            }
            if (store.GetReportedSteps(achievement.Id) < steps)
            {
                store.SetReportedSteps(achievement.Id, steps);
            }
        }

        // PORTED_RVA: 0x588fe34
        private bool TryGetAchievement(string achievementId, out GpgsAchievementDescription achievement)
        {
            achievement = null;
            return !string.IsNullOrEmpty(achievementId)
                && _achievementsById != null
                && _achievementsById.TryGetValue(achievementId, out achievement);
        }

        // PORTED_RVA: 0x5890c14
        private static int GetProgress(GpgsAchievementDescription achievement, GpgsAchievementsProgressStore store)
        {
            return store != null ? store.GetProgress(achievement.Id) : 0;
        }

        // PORTED_RVA: 0x588fe14
        private bool CanChangeProgress()
        {
            return IsInitialized && _store != null;
        }

        // PORTED_RVA: 0x5890c3c
        private static int GetSteps(int progress, int target)
        {
            int clamped = Math.Max(progress, 0);
            return clamped >= target ? target : clamped;
        }
    }
}
