// PORTED_CLASS: Models.PartyRoom.UserTempPendingInviteModel
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Utility.Logger;
using Models.Model.HybridStorageModel;

namespace Models.PartyRoom
{
    public class UserTempPendingInviteModel : HybridStorageModel
    {
        private readonly ILogger _logger;
        // PORTED_RVA: 0x8b172cc
        private static readonly IStrategy _clientStrategy = new ExceptStrategy(new string[] { "d" });
        private const string _pendingInvite = "p";

        // PORTED_RVA: 0x8b16e8c
        // PORTED_RVA: 0x8b17108
        // PORTED_RVA: 0x8b173a8
        public UserTempPendingInviteModel(string id, IEntity entity)
            : base(id, entity, (string propertyId, IValue _) => BuildPropertyFactory(propertyId, entity))
        {
            _logger = entity.Context.Loggers.ToggleableGet("UserTempPendingInviteModel");
        }

        // PORTED_RVA: 0x8b17110
        public bool TryGetPendingInvite(out PartyInvite partyInvite)
        {
            if (TryGetProperty(_pendingInvite, out partyInvite))
            {
                return partyInvite.IsPending();
            }
            return false;
        }

        // PORTED_RVA: 0x8b171a8
        public bool HasPendingInvite()
        {
            return TryGetPendingInvite(out _);
        }

        // PORTED_RVA: 0x8b171c0
        public bool TryGetInvite(out PartyInvite partyInvite)
        {
            return TryGetProperty(_pendingInvite, out partyInvite);
        }

        // PORTED_RVA: 0x8b17230
        private static IProperty BuildPropertyFactory(string id, IEntity entity)
        {
            return new PartyInvite(id, entity, _clientStrategy);
        }
    }
}
