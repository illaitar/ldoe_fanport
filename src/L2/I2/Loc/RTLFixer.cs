// PORTED_CLASS: I2.Loc.RTLFixer

using System;

namespace I2.Loc
{
    public class RTLFixer
    {
        // PORTED_RVA: 0x8c931cc
        public static string Fix(string str)
        {
            return Fix(str, false, true);
        }

        // PORTED_RVA: 0x8c931d8
        public static string Fix(string str, bool rtl)
        {
            if (rtl)
            {
                return Fix(str);
            }
            string[] words = str.Split(' ');
            string result = "";
            string arabicToIgnore = "";
            foreach (string word in words)
            {
                if (char.IsLower(word.ToLower()[word.Length / 2]))
                {
                    result += Fix(arabicToIgnore) + word + " ";
                    arabicToIgnore = "";
                }
                else
                {
                    arabicToIgnore += word + " ";
                }
            }
            if (arabicToIgnore != "")
            {
                result += Fix(arabicToIgnore);
            }
            return result;
        }

        // PORTED_RVA: 0x8c8a30c
        public static string Fix(string str, bool showTashkeel, bool useHinduNumbers)
        {
            string hindi = HindiFixer.Fix(str);
            if (hindi != str)
            {
                return hindi;
            }
            RTLFixerTool.showTashkeel = showTashkeel;
            RTLFixerTool.useHinduNumbers = useHinduNumbers;
            if (str.Contains("\n"))
            {
                str = str.Replace("\n", Environment.NewLine);
            }
            if (str.Contains(Environment.NewLine))
            {
                string[] stringSeparators = new string[] { Environment.NewLine };
                string[] strSplit = str.Split(stringSeparators, StringSplitOptions.None);
                if (strSplit.Length == 0)
                {
                    return RTLFixerTool.FixLine(str);
                }
                if (strSplit.Length == 1)
                {
                    return RTLFixerTool.FixLine(str);
                }
                string outputString = RTLFixerTool.FixLine(strSplit[0]);
                int iteration = 1;
                if (strSplit.Length > 1)
                {
                    while (iteration < strSplit.Length)
                    {
                        outputString += Environment.NewLine + RTLFixerTool.FixLine(strSplit[iteration]);
                        iteration++;
                    }
                }
                return outputString;
            }
            return RTLFixerTool.FixLine(str);
        }

        // PORTED_RVA: 0x8c94370
        public RTLFixer()
        {
        }
    }
}
