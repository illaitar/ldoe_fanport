// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ProducerObjectViewComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ProducerObjectViewComponentDescription : ObjectComponentDescription
    {
        public const string ComponentType = "producer_object_view";

        // PORTED_RVA: 0x5fb626c
        public string StateComponentId { get; }

        // PORTED_RVA: 0x5fb6274
        public string VisualAddressable { get; }

        // PORTED_RVA: 0x5fb627c
        public List<string> States { get; }

        // PORTED_RVA: 0x5fb6284
        public List<ProducerObjectViewBinding> Bindings { get; }

        // PORTED_RVA: 0x5fb628c
        public ProducerObjectViewComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StateComponentId = descrNode.GetString("state_component_id", string.Empty);
            VisualAddressable = descrNode.GetString("visual_addressable", string.Empty);
            States = descrNode.GetStringList("states");
            Bindings = new List<ProducerObjectViewBinding>();
            foreach (IDictionary<string, object> item in descrNode.GetNodeEnumerable("bindings"))
            {
                Bindings.Add(new ProducerObjectViewBinding(item));
            }
        }

        // PORTED_RVA: 0x5fb674c
        public string GetStateName(sbyte index)
        {
            if (index >= 0 && index < States.Count)
            {
                return States[index];
            }
            return null;
        }

        // PORTED_RVA: 0x5fb67d0
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb67d4
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
