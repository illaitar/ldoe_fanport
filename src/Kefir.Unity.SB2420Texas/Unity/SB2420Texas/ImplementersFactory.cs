// PORTED_CLASS: Unity.SB2420Texas.ImplementersFactory
using Unity.SB2420Texas.Google;
using Unity.SB2420Texas.Mock;
using Unity.SB2420Texas.Samsung;

namespace Unity.SB2420Texas
{
    public class ImplementersFactory
    {
        // PORTED_RVA: 0x8c5a480
        public ImplementersFactory()
        {
        }

        // PORTED_RVA: 0x8c5a488
        public IPlatformImplementer CreateGoogle()
        {
            return new GoogleImplementer();
        }

        // PORTED_RVA: 0x8c5a5e4
        public IPlatformImplementer CreateIos()
        {
            return new MockImplementer();
        }

        // PORTED_RVA: 0x8c5a640
        public IPlatformImplementer CreateFake()
        {
            return new MockImplementer();
        }

        // PORTED_RVA: 0x8c5a694
        public IPlatformImplementer CreateSamsung()
        {
            return new SamsungImplementer();
        }
    }
}
