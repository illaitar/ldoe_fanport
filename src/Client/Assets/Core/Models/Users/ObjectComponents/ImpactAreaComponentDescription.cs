// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ImpactAreaComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ImpactAreaComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fb01b8
        public List<string> Impacts { get; }

        // PORTED_RVA: 0x5fb01c0
        public double Distance { get; }

        // PORTED_RVA: 0x5fb01c8
        public bool DistanceFalloff { get; }

        // PORTED_RVA: 0x5fb01d0
        public ImpactAreaComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Impacts = descrNode.GetStringList("impacts");
            Distance = descrNode.GetDouble("distance", 0.0);
            DistanceFalloff = descrNode.GetBool("distance_falloff", false);
        }

        // PORTED_RVA: 0x5fb02d8
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fb02dc
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
