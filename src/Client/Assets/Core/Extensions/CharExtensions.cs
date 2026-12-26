// PORTED_CLASS: Assets.Core.Extensions.CharExtensions
namespace Assets.Core.Extensions
{
    public static class CharExtensions
    {
        // PORTED_RVA: 0x5b60af8
        public static int CharToInt(this char c)
        {
            uint num = (uint)(c - '0');
            if (num > 9u)
            {
                return -1;
            }
            return (int)num;
        }
    }
}
