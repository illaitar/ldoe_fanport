// PORTED_CLASS: Assets.Core.Manager.LdoeHelpshiftEventsListener
using System;
using System.Collections.Generic;
using Client.Game.Dialogs.HelpshiftProvider;
using Helpshift;

namespace Assets.Core.Manager
{
    public sealed class LdoeHelpshiftEventsListener : IHelpshiftEventsListener
    {
        private readonly AnalyticsManager _analyticsManager;

        // PORTED_RVA: 0x57affa4
        public LdoeHelpshiftEventsListener(AnalyticsManager analyticsManager)
        {
            _analyticsManager = analyticsManager;
        }

        // PORTED_RVA: 0x57affd4
        void IHelpshiftEventsListener.HandleHelpshiftEvent(string eventName, Dictionary<string, object> eventData)
        {
            HelpshiftProvider.NotifyHelpshiftEvent(eventName, eventData);
            if (eventName.Equals("receivedUnreadMessageCount"))
            {
                _analyticsManager.SetUnreadMessagesCount(Convert.ToInt32(eventData["count"]));
            }
        }

        // PORTED_RVA: 0x57b010c
        void IHelpshiftEventsListener.AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason)
        {
            HelpshiftProvider.NotifyAuthenticationFailed();
        }
    }
}
