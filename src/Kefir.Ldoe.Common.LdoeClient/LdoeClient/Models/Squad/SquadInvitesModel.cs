// PORTED_CLASS: LdoeClient.Models.Squad.SquadInvitesModel
using System.Collections.Generic;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.SquadReadyCheckInvite;
using Models.Model.SquadSettingsDescription;

namespace LdoeClient.Models.Squad
{
    public class SquadInvitesModel : BaseRejectInvitesModel<ISquadReadyCheckInviteModel>, ISquadInvitesModel, IRejectInvitesModel<ISquadReadyCheckInviteModel>, IInvitesModel<ISquadReadyCheckInviteModel>, IListener
    {
        private readonly IUpdater<IUserTempEntity> _userTempUpdater;
        private readonly ISquadReadyCheckInviteModel _squadInvite;
        private readonly ISquadSettingsDescription _squadSettings;
        private readonly IBattleModel _battleModel;
        private readonly IUserModel _userModel;
        private long _lastTs;
#pragma warning disable 0414
        private readonly IDictionary<ISquadReadyCheckInviteModel, string> _failedInvitesStash;
#pragma warning restore 0414

        // PORTED_RVA: 0x895b45c
        protected override long RealInviteDuration => _squadSettings.ReadyCheckTimeout;

        // PORTED_RVA: 0x895aa94
        public SquadInvitesModel(IUpdater<IUserTempEntity> userTempUpdater, ISquadSettingsDescription squadSettings, IBattleModel battleModel, IUserModel userModel)
        {
            _userTempUpdater = userTempUpdater;
            _squadInvite = userTempUpdater.Entity.SquadReadyCheckInvite;
            _squadSettings = squadSettings;
            _battleModel = battleModel;
            _userModel = userModel;
            _failedInvitesStash = new Dictionary<ISquadReadyCheckInviteModel, string>();
        }

        // PORTED_RVA: 0x895ac88
        private void OnUserTempUpdated(long ts)
        {
            if (_squadInvite.OverTs <= _lastTs)
            {
                return;
            }

            _lastTs = _squadInvite.OverTs;
            if (ValidateInvite(_squadInvite, out string rejectReason))
            {
                OnInviteAdded(_squadInvite);
                return;
            }

            ClientLogger.LogFormat(LogChannel.TRASH, "Invite reject with reason: {0}", rejectReason);
            RejectInvite(_squadInvite, rejectReason);
        }

        // PORTED_RVA: 0x895aea4
        private bool ValidateInvite(ISquadReadyCheckInviteModel inviteModel, out string rejectReason)
        {
            if (_userModel.IsJoinedToRoom && !_battleModel.IsHomeBattle)
            {
                rejectReason = "not_in_home";
                return false;
            }

            if (_userModel.GlobalMapUserModel.CurrentPoint.Id != "home")
            {
                rejectReason = "not_in_home";
                return false;
            }

            if (_userModel.GlobalMapUserModel.TargetPoint != null)
            {
                rejectReason = "not_in_home";
                return false;
            }

            rejectReason = "";
            return true;
        }

        // PORTED_RVA: 0x895b278
        public override void AddListener()
        {
            _userTempUpdater.Updated += OnUserTempUpdated;
        }

        // PORTED_RVA: 0x895b368
        public override void RemoveListener()
        {
            _userTempUpdater.Updated -= OnUserTempUpdated;
        }
    }
}
