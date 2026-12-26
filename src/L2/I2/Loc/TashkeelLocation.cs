// PORTED_CLASS: I2.Loc.TashkeelLocation
namespace I2.Loc
{
    internal class TashkeelLocation
    {
        public char tashkeel;
        public int position;

        // PORTED_RVA: 0x8c95ccc
        public TashkeelLocation(char tashkeel, int position)
        {
            this.tashkeel = tashkeel;
            this.position = position;
        }
    }
}
