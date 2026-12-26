// PORTED_CLASS: Models.Utils.SpellTargetTypeUtils
namespace Models.Utils
{
    public static class SpellTargetTypeUtils
    {
        // PORTED_RVA: 0x8a88290
        public static byte EnumToByte(SpellTargetType type)
        {
            switch (type)
            {
                case SpellTargetType.Air:
                    return 1;
                case SpellTargetType.Uid:
                    return 2;
                case SpellTargetType.Point:
                    return 3;
                default:
                    return 0;
            }
        }

        // PORTED_RVA: 0x8a8829c
        public static SpellTargetType ByteToEnum(byte type)
        {
            switch (type)
            {
                case 1:
                    return SpellTargetType.Air;
                case 2:
                    return SpellTargetType.Uid;
                case 3:
                    return SpellTargetType.Point;
                default:
                    return SpellTargetType.Null;
            }
        }
    }
}
