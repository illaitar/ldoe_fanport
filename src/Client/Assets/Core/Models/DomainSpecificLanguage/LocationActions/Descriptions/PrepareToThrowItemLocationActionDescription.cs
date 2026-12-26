// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PrepareToThrowItemLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PrepareToThrowItemLocationActionDescription : LocationActionDescriptionBase
    {
        public string ItemSlot
        {
            // PORTED_RVA: 0x45e1248
            get;
        }

        public string ActivateState
        {
            // PORTED_RVA: 0x45e1250
            get;
        }

        public bool Inverted
        {
            // PORTED_RVA: 0x45e1258
            get;
        }

        public float SneakThrowBoundTime
        {
            // PORTED_RVA: 0x45e1260
            get;
        }

        public bool IsSneakThrowSupported
        {
            // PORTED_RVA: 0x45e13a4
            get
            {
                return SneakThrowBoundTime > 0f;
            }
        }

        // PORTED_RVA: 0x45e1268
        public PrepareToThrowItemLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ItemSlot = descrNode.GetString("item_slot", string.Empty);
            ActivateState = descrNode.GetString("activate_state", string.Empty);
            Inverted = descrNode.GetBool("inverted");
            SneakThrowBoundTime = descrNode.GetFloat("sneak_throw_bound_time");
        }
    }
}
