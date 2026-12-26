// PORTED_CLASS: I2.Loc.HindiFixer
using System.Linq;

namespace I2.Loc
{
    public class HindiFixer
    {
        // PORTED_RVA: 0x8c91e14
        // PORTED_RVA: 0x8c9227c
        internal static string Fix(string text)
        {
            char[] array = text.ToCharArray();
            bool flag = false;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == '\u093f' && !char.IsWhiteSpace(array[i - 1]) && array[i - 1] != 0)
                {
                    array[i] = array[i - 1];
                    array[i - 1] = '\u093f';
                    flag = true;
                }
                if (i != array.Length - 1)
                {
                    if (array[i] == '\u0907' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u090c';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u0943' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u0944';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u0901' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u0950';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u090b' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u0960';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u0908' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u0961';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u093f' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u0962';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u0940' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u0963';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                    if (array[i] == '\u0964' && array[i + 1] == '\u093c')
                    {
                        array[i] = '\u093d';
                        array[i + 1] = '\0';
                        flag = true;
                    }
                }
            }
            if (!flag)
            {
                return text;
            }
            string text2 = new string(array.Where((char x) => x != 0).ToArray());
            if (text2 == text)
            {
                return text2;
            }
            return text2;
        }

        // PORTED_RVA: 0x8c92204
        public HindiFixer()
        {
        }
    }
}
