// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SpawnConeTraceLocationActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SpawnConeTraceLocationActionDescription : LocationActionDescriptionBase
    {
        public IAmount StartRadius
        {
            // PORTED_RVA: 0x45e42ec
            get;
            // PORTED_RVA: 0x45e42f4
            private set;
        }

        public IAmount GrowTime
        {
            // PORTED_RVA: 0x45e42fc
            get;
            // PORTED_RVA: 0x45e4304
            private set;
        }

        public IAmount MaxRadius
        {
            // PORTED_RVA: 0x45e430c
            get;
            // PORTED_RVA: 0x45e4314
            private set;
        }

        public IAmount LifeTime
        {
            // PORTED_RVA: 0x45e431c
            get;
            // PORTED_RVA: 0x45e4324
            private set;
        }

        public IAmount FinishRadius
        {
            // PORTED_RVA: 0x45e432c
            get;
            // PORTED_RVA: 0x45e4334
            private set;
        }

        public IAmount ReductionTime
        {
            // PORTED_RVA: 0x45e433c
            get;
            // PORTED_RVA: 0x45e4344
            private set;
        }

        public IPointOfInterest StartPoint
        {
            // PORTED_RVA: 0x45e434c
            get;
            // PORTED_RVA: 0x45e4354
            private set;
        }

        public IAmount Lenght
        {
            // PORTED_RVA: 0x45e435c
            get;
            // PORTED_RVA: 0x45e4364
            private set;
        }

        public string TraceId
        {
            // PORTED_RVA: 0x45e436c
            get;
            // PORTED_RVA: 0x45e4374
            private set;
        }

        public int TraceIntId
        {
            // PORTED_RVA: 0x45e437c
            get;
            // PORTED_RVA: 0x45e4384
            private set;
        }

        public float BrushStrength
        {
            // PORTED_RVA: 0x45e438c
            get;
            // PORTED_RVA: 0x45e4394
            private set;
        }

        // PORTED_RVA: 0x45e439c
        public SpawnConeTraceLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("start_radius", 0));
            GrowTime = BuildTypedDescription<IAmount>(descrNode.GetValue("grow_time", 0));
            MaxRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("max_radius", 0));
            LifeTime = BuildTypedDescription<IAmount>(descrNode.GetValue("life_time", 0));
            FinishRadius = BuildTypedDescription<IAmount>(descrNode.GetValue("finish_radius", 0));
            ReductionTime = BuildTypedDescription<IAmount>(descrNode.GetValue("reduction_time", 0));
            StartPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("start_point"));
            Lenght = BuildTypedDescription<IAmount>(descrNode.GetValue("lenght", 1));
            TraceId = descrNode.GetString("trace_id");
            TraceIntId = HashCode.Combine(TraceId);
            BrushStrength = descrNode.GetFloat("brush_strength", 1f);
        }
    }
}
