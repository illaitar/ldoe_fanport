// PORTED_CLASS: Core.Models.Builder.GridHeightDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Extensions;

namespace Core.Models.Builder
{
    public class GridHeightDescription : Description
    {
        // PORTED_RVA: 0x5879780
        public IDictionary<string, IDictionary<string, float>> BuilderTabAndSectionToGridHeight { get; }

        // PORTED_RVA: 0x5879788
        public float DefaultHeight { get; }

        // PORTED_RVA: 0x5879790
        // PORTED_RVA: 0x587a0e8
        public GridHeightDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            DefaultHeight = descrNode.GetFloat("default", 0.3f);
            BuilderTabAndSectionToGridHeight = new Descriptions<IDictionary<string, float>>();
            foreach (KeyValuePair<string, object> pair in descrNode.Where(pair => !pair.Key.Equals("default")))
            {
                BuilderTabAndSectionToGridHeight.Add(pair.Key, descrNode.GetDictionaryStringFloat(pair.Key));
            }
        }

        // PORTED_RVA: 0x5879c40
        public float GetGridHeight(string tabId = "default", string sectionId = "default")
        {
            if (!BuilderTabAndSectionToGridHeight.ContainsKey(tabId))
            {
                return DefaultHeight;
            }

            if (BuilderTabAndSectionToGridHeight[tabId].ContainsKey(sectionId))
            {
                return BuilderTabAndSectionToGridHeight[tabId][sectionId];
            }

            if (BuilderTabAndSectionToGridHeight[tabId].ContainsKey("default"))
            {
                return BuilderTabAndSectionToGridHeight[tabId]["default"];
            }

            return DefaultHeight;
        }
    }
}
