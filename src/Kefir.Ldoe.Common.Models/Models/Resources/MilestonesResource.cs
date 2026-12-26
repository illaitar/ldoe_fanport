// PORTED_CLASS: Models.Resources.MilestonesResource
using System;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Models.Resources
{
    public class MilestonesResource : ScheduledVersionedResource<IMilestonesResourceDescription>
    {
        private readonly LongProperty _claimed = new LongProperty("claimed", 0L);

        public override long Amount
        {
            // PORTED_RVA: 0x8af5150
            get
            {
                ResetIfOutdated();
                return base.Amount;
            }
            // PORTED_RVA: 0x8af5248
            set => base.Amount = value;
        }

        // PORTED_RVA: 0x8af52a0
        public int Claimed
        {
            get
            {
                ResetIfOutdated();
                return (int)_claimed.Value;
            }
        }

        // PORTED_RVA: 0x8adce00
        public MilestonesResource(string id, IEntity entity, IMilestonesResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_claimed);
        }

        // PORTED_RVA: 0x8aee134
        public long ClaimReached()
        {
            int reached = GetReached();
            int claimed = Claimed;
            long total = 0L;
            for (int i = claimed; i < reached; i++)
            {
                total += _description.Rewards[i];
            }
            _claimed.Value = Math.Max(claimed, reached);
            return total;
        }

        // PORTED_RVA: 0x8af52f0
        private int GetReached()
        {
            long amount = Amount;
            for (int i = 0; i < _description.StepsCount; i++)
            {
                if (amount < _description.Thresholds[i])
                {
                    return i;
                }
            }
            return _description.StepsCount;
        }

        // PORTED_RVA: 0x8af51a0
        private void ResetIfOutdated()
        {
            if (IsOutdated())
            {
                _claimed.Value = 0L;
                base.Amount = 0L;
            }
        }
    }
}
