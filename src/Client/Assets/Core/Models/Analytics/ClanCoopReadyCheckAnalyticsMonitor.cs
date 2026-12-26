// PORTED_CLASS: Assets.Core.Models.Analytics.ClanCoopReadyCheckAnalyticsMonitor
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Coop;
using Assets.Core.Manager;
using Models.PartyRoom;

namespace Assets.Core.Models.Analytics
{
    public class ClanCoopReadyCheckAnalyticsMonitor : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly AnalyticsCoopController _analyticsCoopController;
        private PartyRoomInvites _invites;
        private PartyInvite _cachedInvite;

        // PORTED_RVA: 0x5f4b514
        public ClanCoopReadyCheckAnalyticsMonitor(GameManager manager, AnalyticsCoopController analyticsCoopController)
        {
            _manager = manager;
            _analyticsCoopController = analyticsCoopController;
        }

        // PORTED_RVA: 0x5f4b558
        protected override void OnActivate()
        {
            _invites = _manager.Player.Context.SyncModels.UserEntities.UserTempEntity.PartyMembers.PartyInvites;
            _invites.Updated += BattleInvitesOnUpdated;
        }

        // PORTED_RVA: 0x5f4b784
        private void BattleInvitesOnUpdated()
        {
            string currentUserTag = CoopHelper.GetCurrentUserTag(_manager);
            if (_invites.TryGetInvite(currentUserTag, out PartyInvite invite))
            {
                if (_cachedInvite != null)
                {
                    ClearInvite();
                }
                _cachedInvite = invite;
                _cachedInvite.StatusUpdated += CachedInviteOnStatusUpdated;
            }
        }

        // PORTED_RVA: 0x5f4b86c
        private void ClearInvite()
        {
            _cachedInvite.StatusUpdated -= CachedInviteOnStatusUpdated;
            _cachedInvite = null;
        }

        // PORTED_RVA: 0x5f4b910
        private void CachedInviteOnStatusUpdated(int oldStatus, int newStatus, string tag, long index)
        {
            if (oldStatus != 3 && newStatus == 3)
            {
                ClearInvite();
                _analyticsCoopController.ClanCoopReadyCheck(ClanCoopReadyCheckAnalyticsMark.Timeout);
            }
        }

        // PORTED_RVA: 0x5f4b950
        protected override void OnDeactivate()
        {
            _invites.Updated -= BattleInvitesOnUpdated;
            if (_cachedInvite != null)
            {
                ClearInvite();
            }
        }
    }
}
