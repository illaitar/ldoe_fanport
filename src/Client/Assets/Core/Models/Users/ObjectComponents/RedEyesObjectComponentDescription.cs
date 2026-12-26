// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.RedEyesObjectComponentDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class RedEyesObjectComponentDescription : LocationObjectTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fb7068
        public string StateId { get; }

        // PORTED_RVA: 0x5fb7070
        public RedEyesObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StateId = descrNode.GetString("state_id", string.Empty);
        }
    }
}
