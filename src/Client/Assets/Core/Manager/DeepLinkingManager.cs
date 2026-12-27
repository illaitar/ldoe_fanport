// PORTED_CLASS: Assets.Core.Manager.DeepLinkingManager
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Models.DeepLink;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class DeepLinkingManager : ManagerBase
    {
        private AppsFlyerTrackerCallbacks _tracker;

        // PORTED_RVA: 0x579b448
        public DeepLinkingManager(AppsFlyerTrackerCallbacks tracker)
        {
            _tracker = tracker;
        }

        // PORTED_RVA: 0x579b478
        protected override IAwaiter<Unit> OnInit(GameManager manager, IDictionary<string, object> data)
        {
            AttachAppsFlyerTracker();
            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x579b5a4
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x579b518
        private void AttachAppsFlyerTracker()
        {
            _tracker.OnChanged += OnTrackerChaned;
        }

        // PORTED_RVA: 0x579b5a8
        private void DetachAppsFlyerTracker()
        {
            _tracker.OnChanged -= OnTrackerChaned;
        }

        // PORTED_RVA: 0x579b634
        private void OnTrackerChaned()
        {
            if (Manager.GameSceneManager.CurrentScene == null || !Manager.GameSceneManager.CurrentScene.IsShown)
            {
                return;
            }

            InvokeDeepLinks(_tracker.Collection.GetDeepLinksToInvoke());
        }

        // PORTED_RVA: 0x579b69c
        public void InvokeAllDeepLinks()
        {
            if (_tracker == null || _tracker.Collection == null || Manager == null)
            {
                return;
            }
            InvokeDeepLinks(_tracker.Collection.GetDeepLinksToInvoke());
        }

        // PORTED_RVA: 0x579b6cc
        private void InvokeDeepLinks(IEnumerable<DeepLinkRecord> deepLinksToInvoke)
        {
            if (Manager == null || Manager.Context == null || deepLinksToInvoke == null)
            {
                return;
            }
            References references = Manager.Context.References;
            Descriptions<DeepLink> deepLinks = references.DeepLinks;
            BattleContext context = new BattleContext(
                Manager.PlayersManager.Self,
                Manager.SyncContext,
                Manager.LocationsManager.Current,
                references,
                Manager.AnalyticsManager,
                Manager.Context.TsNow,
                Manager.ModelView,
                Manager.Context.Engine,
                Manager.Context.SyncGameManager.UserNow,
                Manager.LocationsManager);

            foreach (DeepLinkRecord record in deepLinksToInvoke)
            {
                if (deepLinks.TryGetValue(record.Id, out DeepLink deepLink) && deepLink.Check(context))
                {
                    deepLink.Invoke(context);
                    Manager.AnalyticsManager.SendAppsflyerEvent("deeplink_use", new Dictionary<string, string>
                    {
                        { "deeplink_url", record.Id }
                    });
                }

                record.Commit();
            }
        }

        // PORTED_RVA: 0x579bbc4
        public (bool, string) GetAnalyticsDeeplink(References references)
        {
            string absoluteURL = Application.absoluteURL;
            if (Uri.IsWellFormedUriString(absoluteURL, UriKind.Absolute))
            {
                string host = new Uri(absoluteURL).Host;
                if (references.DeepLinks.TryGetValue(host, out DeepLink deepLink) && deepLink.Id.StartsWith("event_"))
                {
                    return (true, host);
                }
            }

            return (false, string.Empty);
        }

        // PORTED_RVA: 0x579bd60
        [Conditional("LDOE_LOGS")]
        private void Log(string text)
        {
        }

        // PORTED_RVA: 0x579bd64
        public override void Dispose()
        {
            DetachAppsFlyerTracker();
        }
    }
}
