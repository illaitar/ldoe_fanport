// PORTED_CLASS: LdoeClient.Models.NotificationModel
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Models
{
    public class NotificationModel : INotificationModel
    {
        // PORTED_RVA: 0x8947a04
        // PORTED_RVA: 0x8947ab4
        public event Action<int> ItemBought;

        // PORTED_RVA: 0x8947b64
        // PORTED_RVA: 0x8947c00
        public event Action StallLiked;

        // PORTED_RVA: 0x8947c9c
        public void Update(IValue value)
        {
            string type = value[1].AsString();
            if (type == "stall_like_received")
            {
                StallLiked?.Invoke();
            }
            else if (type == "stall_item_sold")
            {
                ItemBought?.Invoke(value[2].AsInt());
            }
        }

        // PORTED_RVA: 0x8947f14
        public NotificationModel()
        {
        }
    }
}
