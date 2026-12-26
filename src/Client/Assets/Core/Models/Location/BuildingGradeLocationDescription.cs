// PORTED_CLASS: Assets.Core.Models.Location.BuildingGradeLocationDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class BuildingGradeLocationDescription : IBuildingGradeLocationDescription
    {
        // PORTED_RVA: 0x5ced33c
        public int Grade { get; }

        // PORTED_RVA: 0x5ced344
        public string Id { get; }

        // PORTED_RVA: 0x5ced34c
        public ValueTuple<int, int> Position { get; }

        // PORTED_RVA: 0x5ced354
        public bool Broken { get; }

        // PORTED_RVA: 0x5ced35c
        public BuildingGradeLocationDescription(IDictionary<string, object> descrNode)
        {
            Grade = descrNode.GetInt("grade", 0);
            Id = descrNode.GetString("id", string.Empty);
            IList<int> intList = descrNode.GetIntList("position");
            Position = (intList[0], intList[1]);
            Broken = descrNode.GetBool("broken", false);
        }
    }
}
