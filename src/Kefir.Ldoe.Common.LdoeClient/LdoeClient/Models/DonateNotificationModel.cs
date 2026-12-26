// PORTED_CLASS: LdoeClient.Models.DonateNotificationModel
using System;

namespace LdoeClient.Models
{
    public class DonateNotificationModel : IDonateNotificationModel
    {
        // PORTED_RVA: 0x894855c
        // PORTED_RVA: 0x894860c
        public event Action<int> NeedEnergy;

        // PORTED_RVA: 0x89486bc
        public void CallNeedEnergy(int energy)
        {
            NeedEnergy?.Invoke(energy);
        }

        // PORTED_RVA: 0x89486d8
        public DonateNotificationModel()
        {
        }
    }
}
