// PORTED_CLASS: Models.PartyRoom.PartyInvite
using System;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.HybridStorageModel;

namespace Models.PartyRoom
{
    public class PartyInvite : HybridStorageModel
    {
        private readonly StringProperty _destination = new StringProperty("d");
        private readonly StringProperty _memberName = new StringProperty("n");
        private readonly LongProperty _memberIndex = new LongProperty("i", 0L);
        private readonly LongProperty _expiryTs = new LongProperty("e", 0L);
        private readonly IntProperty _status = new IntProperty("s", 0);

        // PORTED_RVA: 0x8b15ed8
        // PORTED_RVA: 0x8b15f88
        public event Action<int, int, string, long> StatusUpdated;

        // PORTED_RVA: 0x8b16038
        public string Name => _memberName.Value;

        // PORTED_RVA: 0x8b16080
        public long Index => _memberIndex.Value;

        // PORTED_RVA: 0x8b160c8
        public long ExpiryTs => _expiryTs.Value;

        // PORTED_RVA: 0x8b16110
        public InviteStatus Status => (InviteStatus)_status.Value;

        // PORTED_RVA: 0x8b16158
        public PartyInvite(string id, IEntity entity, IStrategy strategy)
            : base(id, entity, null, strategy ?? AllKeysStrategy.Instance)
        {
            AddProperties();
            _status.Updated += OnStatusUpdated;
        }

        // PORTED_RVA: 0x8b1641c
        private void AddProperties()
        {
            _data.AddProperty(_destination);
            _data.AddProperty(_memberName);
            _data.AddProperty(_memberIndex);
            _data.AddProperty(_expiryTs);
            _data.AddProperty(_status);
        }

        // PORTED_RVA: 0x8b165a4
        public bool IsPending()
        {
            return Status == InviteStatus.Pending && !IsExpired();
        }

        // PORTED_RVA: 0x8b165d4
        private bool IsExpired()
        {
            return _entity.Context.Timers.Now > ExpiryTs;
        }

        // PORTED_RVA: 0x8b1677c
        private void OnStatusUpdated(int oldValue, int newValue)
        {
            StatusUpdated?.Invoke(oldValue, newValue, Name, Index);
        }
    }
}
