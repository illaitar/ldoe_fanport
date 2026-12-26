// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.CatHouseWorkbenchDescription
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class CatHouseWorkbenchDescription : WorkbenchDescription
    {
        public int AvailableCats;
        public int[] SegmentsValues;
        public string[] SegmentsRecipeIds;

        // PORTED_RVA: 0x5e78d9c
        public CatHouseWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AvailableCats = descrNode.GetInt("available_cats", 4);
            SegmentsValues = descrNode.GetIntList("segments_values").ToArray();
            SegmentsRecipeIds = descrNode.GetNode("recipes").Keys.ToArray();
        }

        // PORTED_RVA: 0x5e78f60
        public int GetSegmentIndex(float currentPoints)
        {
            for (int i = 0; i < SegmentsValues.Length - 1; i++)
            {
                if (currentPoints < SegmentsValues[i + 1])
                {
                    return i + 1;
                }
            }
            return SegmentsValues.Length - 1;
        }
    }
}
