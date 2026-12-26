// PORTED_CLASS: LdoeClient.Models.Battle.RentingOut.StorageTenantModel
using Models.Model.RentalPlanDescription;
using Models.Model.StorageTenant;

namespace LdoeClient.Models.Battle.RentingOut
{
    public class StorageTenantModel : IStorageTenantModel
    {
        private readonly IStorageTenant _tenant;

        // PORTED_RVA: 0x8a2ea84
        public string TagName => _tenant.TagName;

        // PORTED_RVA: 0x8a2eb24
        public long EndTs => _tenant.Ts;

        // PORTED_RVA: 0x8a2ebc8
        public IRentalPlanDescription Plan { get; }

        // PORTED_RVA: 0x8a2ea40
        public StorageTenantModel(IStorageTenant tenant, IRentalPlanDescription plan)
        {
            _tenant = tenant;
            Plan = plan;
        }
    }
}
