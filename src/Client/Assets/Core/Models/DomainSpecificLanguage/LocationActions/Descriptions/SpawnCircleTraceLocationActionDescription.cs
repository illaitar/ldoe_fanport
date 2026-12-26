// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SpawnCircleTraceLocationActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SpawnCircleTraceLocationActionDescription : LocationActionDescriptionBase
    {
        public IAmount StartRadius
        {
            // PORTED_RVA: 0x45e35fc
            get;
        }

        public IAmount GrowTime
        {
            // PORTED_RVA: 0x45e3604
            get;
        }

        public IAmount MaxRadius
        {
            // PORTED_RVA: 0x45e360c
            get;
        }

        public IAmount LifeTime
        {
            // PORTED_RVA: 0x45e3614
            get;
        }

        public IAmount FinishRadius
        {
            // PORTED_RVA: 0x45e361c
            get;
        }

        public IAmount ReductionTime
        {
            // PORTED_RVA: 0x45e3624
            get;
        }

        public IPointOfInterest Center
        {
            // PORTED_RVA: 0x45e362c
            get;
        }

        public string TraceId
        {
            // PORTED_RVA: 0x45e3634
            get;
        }

        public int TraceIntId
        {
            // PORTED_RVA: 0x45e363c
            get;
        }

        public float BrushStrength
        {
            // PORTED_RVA: 0x45e3644
            get;
        }

        // PORTED_RVA: 0x45e364c
        public SpawnCircleTraceLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("start_radius", 0));
            GrowTime = BuildTypedDescription<IAmount>(descrNode.GetValue("grow_time", 0));
            MaxRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("max_radius", 0));
            LifeTime = BuildTypedDescription<IAmount>(descrNode.GetValue("life_time", 0));
            FinishRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("finish_radius", 0));
            ReductionTime = BuildTypedDescription<IAmount>(descrNode.GetValue("reduction_time", 0));
            Center = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("center"));
            TraceId = descrNode.GetString("trace_id");
            TraceIntId = HashCode.Combine(TraceId);
            BrushStrength = descrNode.GetFloat("brush_strength");
        }
    }
}
