// PORTED_CLASS: LdoeClient.Models.Squad.SquadBlockerModel
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.BoolModel;
using Models.Model.SquadLocationDescription;
using Models.Model.SquadReadyCheckInvite;

namespace LdoeClient.Models.Squad
{
    public class SquadBlockerModel : ISquadBlockerModel
    {
        private bool _isBlocked;
        private readonly IUpdater<IUserTempEntity> _userTempUpdater;
        private readonly ISquadReadyCheckInviteModel _squadInvite;
        private readonly ISelectedModel<ISquadLocationDescription> _squadConfirmedLocation;
        private readonly IBoolModel _requesting;

        // PORTED_RVA: 0x895a0d8
        public event BlockedHandler Blocked;

        // PORTED_RVA: 0x895aa8c
        public bool IsBlocked => _isBlocked;

        // PORTED_RVA: 0x895a210
        public SquadBlockerModel(IUpdater<IUserTempEntity> userTempUpdater)
        {
            _userTempUpdater = userTempUpdater;
            IUserTempEntity entity = _userTempUpdater.Entity;
            _squadInvite = entity.SquadReadyCheckInvite;
            _squadConfirmedLocation = entity.SquadLocation;
            _requesting = entity.Requesting;
        }

        // PORTED_RVA: 0x895a434
        public void Block()
        {
            _isBlocked = true;
        }

        // PORTED_RVA: 0x895a440
        private void Update()
        {
            ClientLogger.LogFormat(LogChannel.TRASH, "BlockerUpd Invite: {0}; Location: {1}; Requesting: {2}", _squadInvite.IsInvited, _squadConfirmedLocation.Value != null, _requesting.Value);
            if (!_squadInvite.IsInvited && _squadConfirmedLocation.Value == null && !_requesting.Value && _isBlocked)
            {
                _isBlocked = false;
                Blocked?.Invoke(false);
            }
        }

        // PORTED_RVA: 0x895a8a4
        private void OnUpdated(long ts)
        {
            Update();
        }

        // PORTED_RVA: 0x895a8a8
        public void AddListener()
        {
            _userTempUpdater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x895a998
        public void RemoveListener()
        {
            _userTempUpdater.Updated -= OnUpdated;
        }
    }
}
