// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.AoeInteractionComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class AoeInteractionComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fadd00
        public string CompletedLocationAction { get; }

        // PORTED_RVA: 0x5fadd08
        public List<string> WeaponIds { get; set; }

        // PORTED_RVA: 0x5fadd18
        public double Distance { get; }

        // PORTED_RVA: 0x5fadd20
        public double DistanceSqr { get; }

        // PORTED_RVA: 0x5fadd28
        public IDictionary<string, object> CompletedData { get; }

        // PORTED_RVA: 0x5fadd30
        public AoeInteractionComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WeaponIds = descrNode.GetStringList("weapon_ids");
            CompletedLocationAction = descrNode.GetString("completed_location_action", string.Empty);
            Distance = descrNode.GetDouble("distance", 0.0);
            CompletedData = RawNodeDetacher.DetachRawNode(descrNode.GetNode("completed_data"));
            DistanceSqr = Distance * Distance;
        }

        // PORTED_RVA: 0x5fadeac
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fadeb0
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
