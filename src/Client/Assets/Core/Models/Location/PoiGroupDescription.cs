// PORTED_CLASS: Assets.Core.Models.Location.PoiGroupDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class PoiGroupDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0a97c
        // PORTED_RVA: 0x5d0a984
        public IList<PoiGroupEntryDescription> Entries { get; set; }

        // PORTED_RVA: 0x5d0a98c
        // PORTED_RVA: 0x5d0aa10
        public PoiGroupDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Entries = CreateEntries(descrNode.GetNodeList("entries"));

            static List<PoiGroupEntryDescription> CreateEntries(IList<IDictionary<string, object>> nodeList)
            {
                List<PoiGroupEntryDescription> entries = new List<PoiGroupEntryDescription>(nodeList.Count);
                foreach (IDictionary<string, object> node in nodeList)
                {
                    string entryId = node.GetString("id", string.Empty);
                    entries.Add(new PoiGroupEntryDescription(entryId, node));
                }
                return entries;
            }
        }

        // PORTED_RVA: 0x5d0ae64
        public PoiGroupDescription(string id)
            : base(id, null)
        {
            Entries = new List<PoiGroupEntryDescription>();
        }
    }
}
