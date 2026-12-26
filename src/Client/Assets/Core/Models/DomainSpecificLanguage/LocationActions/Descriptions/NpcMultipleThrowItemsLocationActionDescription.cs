// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.NpcMultipleThrowItemsLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class NpcMultipleThrowItemsLocationActionDescription : LocationActionDescriptionBase
    {
        public List<ThrowItemDescription> ThrowItems
        {
            // PORTED_RVA: 0x45dfb28
            get;
        }

        public float PrepareThrowTime
        {
            // PORTED_RVA: 0x45dfb30
            get;
        }

        public float TimeToThrowComplete
        {
            // PORTED_RVA: 0x45dfb38
            get;
        }

        public float SpeedCoeff
        {
            // PORTED_RVA: 0x45dfb40
            get;
        }

        public float AdditionalHeight
        {
            // PORTED_RVA: 0x45dfb48
            get;
        }

        public bool KeepDefault
        {
            // PORTED_RVA: 0x45dfb50
            get;
        }

        public float FlightTime
        {
            // PORTED_RVA: 0x45dfb58
            get;
        }

        public float Radius
        {
            // PORTED_RVA: 0x45dfb60
            get;
        }

        // PORTED_RVA: 0x45df58c
        public NpcMultipleThrowItemsLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> throwItemsNodes = descrNode.GetNodeList("throw_items");
            ThrowItems = new List<ThrowItemDescription>(throwItemsNodes.Count);
            foreach (IDictionary<string, object> node in throwItemsNodes)
            {
                ThrowItems.Add(new ThrowItemDescription(node));
            }
            PrepareThrowTime = descrNode.GetFloat("prepare_throw_time");
            TimeToThrowComplete = descrNode.GetFloat("time_to_throw_complete");
            SpeedCoeff = descrNode.GetFloat("speed_coeff", 1f);
            AdditionalHeight = descrNode.GetFloat("additional_height");
            KeepDefault = descrNode.GetBool("keep_default");
            FlightTime = descrNode.GetFloat("flight_time");
            Radius = descrNode.GetFloat("radius");
        }
    }
}
