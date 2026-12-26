// PORTED_CLASS: Assets.Core.Models.Placement.PlacementAllocatedPlace
namespace Assets.Core.Models.Placement
{
    public readonly struct PlacementAllocatedPlace
    {
        public int GroupIndex { get; }
        public int PlaceIndex { get; }
        public string CandidateId { get; }

        // PORTED_RVA: 0x5caa528
        public PlacementAllocatedPlace(int groupIndex, int placeIndex, string candidateId)
        {
            GroupIndex = groupIndex;
            PlaceIndex = placeIndex;
            CandidateId = candidateId;
        }
    }
}
