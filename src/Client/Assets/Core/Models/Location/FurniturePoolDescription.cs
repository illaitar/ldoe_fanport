// PORTED_CLASS: Assets.Core.Models.Location.FurniturePoolDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class FurniturePoolDescription : IDescription, IIdentified
    {
        // PORTED_RVA: 0x5cf0dc8
        public string Id { get; }

        // PORTED_RVA: 0x5cf0dd0
        public IReadOnlyList<FurniturePoolEntryDescription> Entries { get; }

        // PORTED_RVA: 0x5cedf6c
        public FurniturePoolDescription(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Entries = CreateEntries(descrNode.GetNodeList("entries"));
        }

        // PORTED_RVA: 0x5cf11d4
        public FurniturePoolEntryDescription FindEntry(string entryId)
        {
            foreach (FurniturePoolEntryDescription entry in Entries)
            {
                if (entry.Id == entryId)
                {
                    return entry;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5cf0dd8
        private static List<FurniturePoolEntryDescription> CreateEntries(IList<IDictionary<string, object>> rawEntries)
        {
            List<FurniturePoolEntryDescription> entries = new List<FurniturePoolEntryDescription>(rawEntries.Count);
            foreach (IDictionary<string, object> rawEntry in rawEntries)
            {
                entries.Add(new FurniturePoolEntryDescription(rawEntry));
            }
            return entries;
        }
    }
}
