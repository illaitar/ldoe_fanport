// PORTED_CLASS: Client.Game.Dialogs.HelpshiftProvider.HelpshiftProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Client.Game.Dialogs.HelpshiftProvider.HelpshiftInstallers;
using Helpshift;

namespace Client.Game.Dialogs.HelpshiftProvider
{
    public static class HelpshiftProvider
    {
        // LDOE_PATCH: strip remote Kefir Helpshift URL
        private const string HelpCenterUrl = "";
        private static readonly TimeSpan ShowFaQsTimeout = TimeSpan.FromSeconds(5.0);
        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        private static readonly IDebugLogger Logger = null;
        private static bool _isInitialized;
        private static bool _isInstalled;
        private static CancellationTokenSource _pendingCts;

        // DISABLED_SCOPE: Helpshift mobile support SDK unavailable in standalone offline macOS build
        public static bool IsInitialized => _isInitialized;
        public static void Init() { }
        private static void AttachToEditor() { }
        public static void Dispose() { _isInitialized = false; _isInstalled = false; }
        private static IHelpshiftInstaller GetHelpshiftInstaller() => null;
        public static void SetEventsListener(IHelpshiftEventsListener eventsListener) { }
        public static void RequestUnreadMessageCount() { }
        public static bool IsAvailable(GameManager manager) => false;
        public static void ShowFaQs(GameManager manager) { }
        private static void ShowFaQsWithFallback(GameManager manager) { }
        private static void ClearPending(CancellationTokenSource cts) { }
        private static bool TryOpenHelpshift(GameManager manager) => false;
        private static void OpenAttempted(bool attempted) { }
        public static void NotifyHelpshiftEvent(string eventName, Dictionary<string, object> eventData) { }
        public static void NotifyAuthenticationFailed() { }
        private static void OpenStarted() { }
        private static void OpenFailed() { }
        private static void OpenHelpCenterInBrowser() { }
        private static Dictionary<string, object> GetConfigMap(GameManager manager) => new Dictionary<string, object>();
        private static Dictionary<string, object> GenerateHelpshiftMetadata(GameManager manager) => new Dictionary<string, object>();
        private static List<string> GenerateHelpshiftTags(GameManager manager) => new List<string>();
        private static void TryAddString(this IDictionary<string, object> metadata, string key, string value) { }
        private static void TryAddCoins(this IDictionary<string, object> metadata, string key, EntityContext entityContext) { }
        private static void TryAddExperience(this IDictionary<string, object> metadata, string key, IExperienceResource experienceResource) { }
        private static void TryAddDateTime(this IDictionary<string, object> metadata, string key, double? ts) { }
        private static void TryAddTransactions(this IDictionary<string, object> metadata, string countKey, string costKey, TransactionManager transactionManager) { }
        private static void TryAddConnected(this ICollection<string> tags, string key, bool kefirIdLinked) { }
        private static void TryAddVipStatus(this ICollection<string> tags, Func<float, string> keySelector, TransactionManager transactionManager) { }
        private static void ResetStatics() { _isInitialized = false; _isInstalled = false; _pendingCts = null; }
    }
}
