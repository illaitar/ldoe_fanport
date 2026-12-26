// PORTED_CLASS: Framework.Legacy.Core.Checksum.Crc32
namespace Framework.Legacy.Core.Checksum
{
    public class Crc32 : Checksum
    {
        private readonly uint[] _table = new uint[256];

        // PORTED_RVA: 0x88f1d08
        public Crc32()
        {
            for (uint i = 0; i < _table.Length; i++)
            {
                uint temp = i;
                for (int j = 8; j > 0; j--)
                {
                    if ((temp & 1) == 1)
                    {
                        temp = (temp >> 1) ^ 0xEDB88320u;
                    }
                    else
                    {
                        temp >>= 1;
                    }
                }
                _table[i] = temp;
            }
        }

        // PORTED_RVA: 0x88f1de0
        public override long Compute(byte[] bytes)
        {
            uint crc = 0xFFFFFFFFu;
            for (int i = 0; i < bytes.Length; i++)
            {
                byte index = (byte)(crc ^ bytes[i]);
                crc = (crc >> 8) ^ _table[index];
            }
            return ~crc;
        }
    }
}
