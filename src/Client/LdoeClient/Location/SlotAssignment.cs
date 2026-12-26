// PORTED_CLASS: LdoeClient.Location.SlotAssignment
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace LdoeClient.Location
{
    public readonly struct SlotAssignment
    {
        public readonly int SlotIndex;
        public readonly string EntryId;
        public readonly bool Required;

        // PORTED_RVA: 0x510eb4c
        public SlotAssignment(int slotIndex, string entryId, bool required)
        {
            SlotIndex = slotIndex;
            EntryId = entryId;
            Required = required;
        }
    }
}
