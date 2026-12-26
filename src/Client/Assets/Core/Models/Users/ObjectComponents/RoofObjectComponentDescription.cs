// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.RoofObjectComponentDescription
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class RoofObjectComponentDescription : ObjectComponentDescription
    {
        private const string _componentWithTriggerIdKey = "component_with_trigger_id";
        private const string _defaultComponentWithTriggerId = "location_trigger";

        // PORTED_RVA: 0x5fb71d4
        public float Delay { get; }

        // PORTED_RVA: 0x5fb71dc
        public string PrefabAddressables { get; }

        // PORTED_RVA: 0x5fb71e4
        public string TriggerId { get; }

        // PORTED_RVA: 0x5fb71ec
        public string ComponentWithTriggerId { get; }

        // PORTED_RVA: 0x5fb71f4
        public List<RoofPart> Parts { get; }

        // PORTED_RVA: 0x5fb71fc
        public bool DeclaresTriggerId { get; }

        // PORTED_RVA: 0x5fb7204
        public bool DeclaresComponentWithTriggerId { get; }

        // PORTED_RVA: 0x5fb720c
        public bool DeclaresDelay { get; }

        // PORTED_RVA: 0x5fb7214
        public RoofObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Delay = descrNode.GetFloat("delay", 0f);
            PrefabAddressables = descrNode.GetString("prefab_addressables", string.Empty);
            TriggerId = descrNode.GetString("trigger_id", string.Empty);
            ComponentWithTriggerId = descrNode.GetString(_componentWithTriggerIdKey, _defaultComponentWithTriggerId);
            DeclaresTriggerId = descrNode.ContainsKey("trigger_id");
            DeclaresComponentWithTriggerId = descrNode.ContainsKey(_componentWithTriggerIdKey);
            DeclaresDelay = descrNode.ContainsKey("delay");
            Parts = RoofPartsJson.Parse(descrNode);
        }

        // PORTED_RVA: 0x5fb7974
        [Conditional("UNITY_EDITOR")]
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5fb7978
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb797c
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
