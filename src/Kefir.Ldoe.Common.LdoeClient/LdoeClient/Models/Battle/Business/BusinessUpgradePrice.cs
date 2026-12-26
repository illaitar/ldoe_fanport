// PORTED_CLASS: LdoeClient.Models.Battle.Business.BusinessUpgradePrice
using System;

namespace LdoeClient.Models.Battle.Business
{
    public abstract class BusinessUpgradePrice : IBusinessUpgradePrice
    {
        private bool _isPayed;

        // PORTED_RVA: 0x8a5d808
        // PORTED_RVA: 0x8a5d8a4
        public event Action Payed;

        public abstract int Amount { get; }

        public bool IsPayed
        {
            // PORTED_RVA: 0x8a5d940
            get => _isPayed;
            // PORTED_RVA: 0x8a5d948
            set
            {
                _isPayed = value;
                Payed?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a5d69c
        protected BusinessUpgradePrice(bool isPayed)
        {
            _isPayed = isPayed;
        }
    }
}
