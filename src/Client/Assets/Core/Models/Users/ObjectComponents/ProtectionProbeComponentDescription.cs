// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ProtectionProbeComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ProtectionProbeComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb67d8
        public string HealthComponentId { get; }

        // PORTED_RVA: 0x5fb67e0
        public string StateComponentId { get; }

        // PORTED_RVA: 0x5fb67e8
        public string ProducerId { get; }

        // PORTED_RVA: 0x5fb67f0
        public string InterruptEventId { get; }

        // PORTED_RVA: 0x5fb67f8
        public sbyte ActiveState { get; }

        // PORTED_RVA: 0x5fb6800
        public sbyte IdleState { get; }

        // PORTED_RVA: 0x5fb6808
        public int RepairHealth { get; }

        // PORTED_RVA: 0x5fb6810
        public ProtectionProbeComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HealthComponentId = descrNode.GetString("health_component_id", "object_health");
            StateComponentId = descrNode.GetString("state_component_id", "protection_probe_state");
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            InterruptEventId = descrNode.GetString("interrupt_event_id", string.Empty);
            ActiveState = (sbyte)descrNode.GetInt("active_state", 1);
            IdleState = (sbyte)descrNode.GetInt("idle_state", 0);
            RepairHealth = descrNode.GetInt("repair_health", 0);
        }

        // PORTED_RVA: 0x5fb6a38
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb6a3c
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
