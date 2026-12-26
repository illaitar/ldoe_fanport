// PORTED_CLASS: Models.PartyRoom.PartyRoomInvites
using System.Collections.Generic;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.HybridStorageModel;

namespace Models.PartyRoom
{
    public class PartyRoomInvites : HybridStorageModel
    {
        private readonly IStrategy _invitesStrategy;

        // PORTED_RVA: 0x8b167e8
        // PORTED_RVA: 0x8b16968
        // PORTED_RVA: 0x8b16b14
        public PartyRoomInvites(string id, IEntity entity, IStrategy invitesStrategy = null)
            : base(id, entity, (string propertyId, IValue _) => BuildPropertyFactory(propertyId, entity, invitesStrategy))
        {
            _invitesStrategy = invitesStrategy ?? AllKeysStrategy.Instance;
        }

        // PORTED_RVA: 0x8b16970
        public bool HasPendingInvite(string tag)
        {
            if (TryGetProperty(tag, out PartyInvite invite))
            {
                return invite.IsPending();
            }
            return false;
        }

        // PORTED_RVA: 0x8b169f4
        public bool TryGetInvite(string tag, out PartyInvite invite)
        {
            return TryGetProperty(tag, out invite);
        }

        // PORTED_RVA: 0x8b16a54
        public IEnumerable<PartyInvite> GetAllInvites()
        {
            return GetProperties<PartyInvite>();
        }

        // PORTED_RVA: 0x8b16a9c
        public void ClearInvites()
        {
            Clear();
        }

        // PORTED_RVA: 0x8b16aa4
        private static IProperty BuildPropertyFactory(string id, IEntity entity, IStrategy invitesStrategy)
        {
            return new PartyInvite(id, entity, invitesStrategy);
        }
    }
}
