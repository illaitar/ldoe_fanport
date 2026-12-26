// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.PlumbingSourcesBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class PlumbingSourcesBehaviourDescription : LocationBehaviourDescriptionBase
    {
        // PORTED_RVA: 0x5d4593c
        public string PlumbingComponentId { get; }

        // PORTED_RVA: 0x5d45944
        public string PlumbingSourcesComponentId { get; }

        // PORTED_RVA: 0x5d4594c
        public PlumbingSourcesBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PlumbingComponentId = descrNode.GetString("cid_plumbing", string.Empty);
            PlumbingSourcesComponentId = descrNode.GetString("cid_plumbing_sources", string.Empty);
        }

        // PORTED_RVA: 0x5d45a24
        public override IEnumerable<string> GetComponentIds()
        {
            yield return PlumbingComponentId;
            yield return PlumbingSourcesComponentId;
        }

        // PORTED_RVA: 0x5d45ad8
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d45b24
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d45bc4
        public void InitPlumbingSources(IBuilderModel builder, BuilderPipesLocationComponent pipes, PipeWaterFlowLocationComponent pipeWaterFlow)
        {
        }

        // PORTED_RVA: 0x5d45bc8
        public void OnPipeStatusChanged(PipeWaterFlowLocationComponent pipeWaterFlow, int cellindex, PipeStatus oldstatus, PipeStatus newstatus)
        {
        }
    }
}
