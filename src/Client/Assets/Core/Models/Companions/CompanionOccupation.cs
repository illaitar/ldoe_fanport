// PORTED_CLASS: Assets.Core.Models.Companions.CompanionOccupation
namespace Assets.Core.Models.Companions
{
    public readonly struct CompanionOccupation
    {
        // PORTED_RVA: 0x609288c
        public static readonly CompanionOccupation None = new CompanionOccupation(CompanionOccupationKind.None, string.Empty);

        public readonly CompanionOccupationKind Kind;
        public readonly string TargetId;

        // PORTED_RVA: 0x6092854
        public bool IsBusy => Kind != CompanionOccupationKind.None;

        // PORTED_RVA: 0x6092864
        public CompanionOccupation(CompanionOccupationKind kind, string targetId)
        {
            Kind = kind;
            TargetId = targetId ?? string.Empty;
        }
    }
}
