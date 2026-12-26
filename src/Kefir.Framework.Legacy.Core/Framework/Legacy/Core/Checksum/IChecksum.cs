// PORTED_CLASS: Framework.Legacy.Core.Checksum.IChecksum
namespace Framework.Legacy.Core.Checksum
{
    public interface IChecksum
    {
        long Compute(byte[] bytes);
    }
}
