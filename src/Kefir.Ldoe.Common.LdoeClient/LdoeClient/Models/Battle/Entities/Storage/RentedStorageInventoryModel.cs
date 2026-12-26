// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Storage.RentedStorageInventoryModel
#pragma warning disable 0414
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Inventories;
using Models.Model.RentalPlanDescription;
using Models.Model.RentedStorage;
using Models.Model.RentedStoragesSettingsDescription;

namespace LdoeClient.Models.Battle.Entities.Storage
{
    public class RentedStorageInventoryModel : BaseStorageInventoryModel
    {
        private readonly INow _now;
        private readonly LongTsModel _expirationTs;
        private readonly IRentedStoragesSettingsDescription _rentedStoragesSettings;

        // PORTED_RVA: 0x8a4f3a8
        public override bool IsPermanent => false;

        // PORTED_RVA: 0x8a4f3b0
        public override bool HasPlan => Storage.Plan.Value != null;

        // PORTED_RVA: 0x8a4f4d4
        public override long ExpirationTs => _expirationTs.Value;

        // PORTED_RVA: 0x8a4f4f0
        public override long TimeLeft => Math.Max(ExpirationTs - (long)_now.Get, 0L);

        // PORTED_RVA: 0x8a4f5cc
        public override string OwnerTagName => Storage.TagName;

        // PORTED_RVA: 0x8a4edcc
        public RentedStorageInventoryModel(
            IRentedStorage storage,
            IInventoryModel inventory,
            INow now,
            int index,
            ILongField expirationTs,
            ITimers timers,
            IRentedStoragesSettingsDescription rentedStoragesSettings)
            : base(storage, inventory, index)
        {
            _now = now;
            _rentedStoragesSettings = rentedStoragesSettings;
            _expirationTs = new LongTsModel(expirationTs, timers);
        }

        // PORTED_RVA: 0x8a4eea4
        private void OnTsChanged(long oldValue, long newValue)
        {
            if (HasPlan)
            {
                CallRenewed();
            }
        }

        // PORTED_RVA: 0x8a4eee4
        private void OnValueChanged(
            ISelectedModel<IRentalPlanDescription> model,
            IRentalPlanDescription oldValue,
            IRentalPlanDescription newValue)
        {
            if (oldValue == null && newValue != null)
            {
                CallSubscribed();
            }
            else if (oldValue != null && newValue == null)
            {
                CallUnsubscribed();
            }
        }

        // PORTED_RVA: 0x8a4ef20
        private void OnElapsed()
        {
            CallExpired();
        }

        // PORTED_RVA: 0x8a4ef3c
        public override void AddListeners()
        {
            _expirationTs.AddListeners();
            _expirationTs.ValueChanged += OnTsChanged;
            _expirationTs.Elapsed += OnElapsed;
            Storage.Plan.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8a4f170
        public override void RemoveListeners()
        {
            _expirationTs.RemoveListeners();
            _expirationTs.ValueChanged -= OnTsChanged;
            _expirationTs.Elapsed -= OnElapsed;
            Storage.Plan.ValueChanged -= OnValueChanged;
        }
    }
}
