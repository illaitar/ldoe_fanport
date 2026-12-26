// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.BuilderPlumbingLocationComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions
{
    public class BuilderPlumbingLocationComponentDescription : LocationComponentDescriptionBase
    {
        // PORTED_RVA: 0x5d3d54c
        public string SupplyId { get; }

        // PORTED_RVA: 0x5d3d554
        public string BuildingType { get; }

        // PORTED_RVA: 0x5d3d55c
        public IList<PipeLocationDescription> PrebuildPipes { get; }

        // PORTED_RVA: 0x5d3d564
        public BuilderPlumbingLocationComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SupplyId = descrNode.GetString("supply_id", string.Empty);
            BuildingType = descrNode.GetString("building_type", string.Empty);
            List<PipeLocationDescription> list = new List<PipeLocationDescription>();
            IList<IDictionary<string, object>> prebuildPipes = descrNode.GetNodeList("prebuild_pipes");
            foreach (IDictionary<string, object> node in prebuildPipes)
            {
                list.Add(new PipeLocationDescription(node));
            }
            PrebuildPipes = list;
        }
    }
}
