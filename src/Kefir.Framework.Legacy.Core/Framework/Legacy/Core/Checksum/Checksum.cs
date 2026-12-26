// PORTED_CLASS: Framework.Legacy.Core.Checksum.Checksum
namespace Framework.Legacy.Core.Checksum
{
    public abstract class Checksum : IChecksum
    {
        public abstract long Compute(byte[] bytes);

        // PORTED_RVA: 0x88f1d00
        protected Checksum()
        {
        }
    }
}
