// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.TransportUpgradeModuleCharacterStateTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    internal class TransportUpgradeModuleCharacterStateTriggerDescription : global::Assets.Core.Manager.Triggers.Description.StateTriggerDescription
    {
        // PORTED_RVA: 0x57d4ad8
        public string AvatarId { get; }

        // PORTED_RVA: 0x57d4ae0
        public TransportUpgradeModuleCharacterStateTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AvatarId = descrNode.GetString("avatar_id", "");
        }
    }
}
