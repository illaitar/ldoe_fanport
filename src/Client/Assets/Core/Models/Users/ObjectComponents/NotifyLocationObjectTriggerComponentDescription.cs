// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.NotifyLocationObjectTriggerComponentDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public sealed class NotifyLocationObjectTriggerComponentDescription : LocationTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fb4044
        public Vector3 Offset { get; }

        // PORTED_RVA: 0x5fb4050
        public string NotificationTerm { get; }

        // PORTED_RVA: 0x5fb4058
        public string NotificationIcon { get; }

        // PORTED_RVA: 0x5fb4060
        public NotifyLocationObjectTriggerComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Offset = descrNode.GetVector3("offset", default(Vector3));
            NotificationTerm = descrNode.GetString("notification_term", string.Empty);
            NotificationIcon = descrNode.GetString("notification_icon", string.Empty);
        }
    }
}
