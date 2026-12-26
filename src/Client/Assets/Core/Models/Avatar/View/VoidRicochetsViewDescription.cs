// PORTED_CLASS: Assets.Core.Models.Avatar.View.VoidRicochetsViewDescription

namespace Assets.Core.Models.Avatar.View
{
    public class VoidRicochetsViewDescription : IRicochetsViewDescription
    {
        // PORTED_RVA: 0x5f41d90
        public static VoidRicochetsViewDescription Instance { get; } = new VoidRicochetsViewDescription();

        // PORTED_RVA: 0x5f41de8
        public bool Enabled => false;

        // PORTED_RVA: 0x5f41df0
        private VoidRicochetsViewDescription()
        {
        }

        // PORTED_RVA: 0x5f41df8
        public bool TryGetRicochetView(string ricochetType, out RicochetViewDescription ricochetView)
        {
            ricochetView = null;
            return false;
        }
    }
}
