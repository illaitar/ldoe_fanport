// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeLocationDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class PipeLocationDescription
    {
        // PORTED_RVA: 0x5d37ca0
        public ValueTuple<int, int> Position { get; }
        // PORTED_RVA: 0x5d37ca8
        public int GradeIndex { get; }

        // PORTED_RVA: 0x5d37cb0
        public PipeLocationDescription(IDictionary<string, object> descrNode)
        {
            IList<int> pos = descrNode.GetIntList("position");
            Position = new ValueTuple<int, int>(pos[0], pos[1]);
            GradeIndex = descrNode.GetInt("grade_index", 0);
        }
    }
}
