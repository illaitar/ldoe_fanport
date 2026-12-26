// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Sharing.StandaloneSharing
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.PlatformDependencySystems.Sharing
{
    public class StandaloneSharing : SocialSharing
    {
        // PORTED_RVA: 0x482a1c0
        public override void Share(string subject, string message, byte[] bytes)
        {
            Print(subject, message, bytes.Length);
        }

        // PORTED_RVA: 0x482a1d0
        public StandaloneSharing()
        {
        }
    }
}
