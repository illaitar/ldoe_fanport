// PORTED_CLASS: Extensions.UIColorExtension
using UnityEngine;

namespace Extensions
{
    public static class UIColorExtension
    {
        // PORTED_RVA: 0x60b65ac
        public static Color GetPreparedColor(Color color, Color spriteItemColor)
        {
            Color32 c = color;
            byte r = FormatColorToNotEven(c.r);
            byte g = FormatColorToNotEven(c.g);
            byte b = FormatColorToNotEven(c.b);
            if (spriteItemColor == Color.red)
            {
                r = FormatColorToEven(c.r);
            }
            else if (spriteItemColor == Color.green)
            {
                g = FormatColorToEven(c.g);
            }
            else if (spriteItemColor == Color.blue)
            {
                b = FormatColorToEven(c.b);
            }
            return new Color32(r, g, b, c.a);
        }

        // PORTED_RVA: 0x60b66c8
        public static Color GetPreparedColor(Color color, int colorChannel)
        {
            Color32 c = color;
            byte r = FormatColorToNotEven(c.r);
            byte g = FormatColorToNotEven(c.g);
            byte b = FormatColorToNotEven(c.b);
            if (colorChannel == 0)
            {
                r = FormatColorToEven(c.r);
            }
            else if (colorChannel == 1)
            {
                g = FormatColorToEven(c.g);
            }
            else if (colorChannel == 2)
            {
                b = FormatColorToEven(c.b);
            }
            return new Color32(r, g, b, c.a);
        }

        // PORTED_RVA: 0x60b66b8
        private static byte FormatColorToNotEven(int colorChannelInt)
        {
            return (byte)(colorChannelInt | 1);
        }

        // PORTED_RVA: 0x60b66c0
        private static byte FormatColorToEven(int colorChannelInt)
        {
            return (byte)(colorChannelInt & ~1);
        }
    }
}
