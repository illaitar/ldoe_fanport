// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationReferences.DurabilityRebalanceChange
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Users.Migrations.MigrationReferences
{
    public readonly struct DurabilityRebalanceChange
    {
        public readonly int From;
        public readonly int To;

        // PORTED_RVA: 0x604a858
        public DurabilityRebalanceChange(int from, int to)
        {
            From = from;
            To = to;
        }
    }
}
