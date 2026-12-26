// PORTED_CLASS: I2.Loc.RTLFixerTool

using System;
using System.Collections.Generic;

namespace I2.Loc
{
    internal class RTLFixerTool
    {
        internal static bool showTashkeel = true;
        internal static bool useHinduNumbers = false;

        // PORTED_RVA: 0x8c96c7c
        static RTLFixerTool()
        {
            showTashkeel = true;
            useHinduNumbers = false;
        }

        // PORTED_RVA: 0x8c95cfc
        internal static string RemoveTashkeel(string str, out List<TashkeelLocation> tashkeelLocation)
        {
            tashkeelLocation = new List<TashkeelLocation>();
            char[] letters = str.ToCharArray();
            int index = 0;
            for (int i = 0; i < letters.Length; i++)
            {
                if (letters[i] == (char)0x064B)
                {
                    tashkeelLocation.Add(new TashkeelLocation((char)0x064B, i));
                    index++;
                }
                else if (letters[i] == (char)0x064C)
                {
                    tashkeelLocation.Add(new TashkeelLocation((char)0x064C, i));
                    index++;
                }
                else if (letters[i] == (char)0x064D)
                {
                    tashkeelLocation.Add(new TashkeelLocation((char)0x064D, i));
                    index++;
                }
                else if (letters[i] == (char)0x064E)
                {
                    if (index > 0 && tashkeelLocation[index - 1].tashkeel == (char)0x0651)
                    {
                        tashkeelLocation[index - 1].tashkeel = (char)0xFC60;
                        continue;
                    }
                    tashkeelLocation.Add(new TashkeelLocation((char)0x064E, i));
                    index++;
                }
                else if (letters[i] == (char)0x064F)
                {
                    if (index > 0 && tashkeelLocation[index - 1].tashkeel == (char)0x0651)
                    {
                        tashkeelLocation[index - 1].tashkeel = (char)0xFC61;
                        continue;
                    }
                    tashkeelLocation.Add(new TashkeelLocation((char)0x064F, i));
                    index++;
                }
                else if (letters[i] == (char)0x0650)
                {
                    if (index > 0 && tashkeelLocation[index - 1].tashkeel == (char)0x0651)
                    {
                        tashkeelLocation[index - 1].tashkeel = (char)0xFC62;
                        continue;
                    }
                    tashkeelLocation.Add(new TashkeelLocation((char)0x0650, i));
                    index++;
                }
                else if (letters[i] == (char)0x0651)
                {
                    if (index > 0)
                    {
                        if (tashkeelLocation[index - 1].tashkeel == (char)0x064E)
                        {
                            tashkeelLocation[index - 1].tashkeel = (char)0xFC60;
                            continue;
                        }
                        if (tashkeelLocation[index - 1].tashkeel == (char)0x064F)
                        {
                            tashkeelLocation[index - 1].tashkeel = (char)0xFC61;
                            continue;
                        }
                        if (tashkeelLocation[index - 1].tashkeel == (char)0x0650)
                        {
                            tashkeelLocation[index - 1].tashkeel = (char)0xFC62;
                            continue;
                        }
                    }
                    tashkeelLocation.Add(new TashkeelLocation((char)0x0651, i));
                    index++;
                }
                else if (letters[i] == (char)0x0652)
                {
                    tashkeelLocation.Add(new TashkeelLocation((char)0x0652, i));
                    index++;
                }
                else if (letters[i] == (char)0x0653)
                {
                    tashkeelLocation.Add(new TashkeelLocation((char)0x0653, i));
                    index++;
                }
            }

            string[] split = str.Split(new char[]
            {
                (char)0x064B,
                (char)0x064C,
                (char)0x064D,
                (char)0x064E,
                (char)0x064F,
                (char)0x0650,
                (char)0x0651,
                (char)0x0652,
                (char)0x0653,
                (char)0xFC60,
                (char)0xFC61,
                (char)0xFC62
            });
            str = "";
            foreach (string s in split)
            {
                str += s;
            }
            return str;
        }

        // PORTED_RVA: 0x8c9622c
        internal static char[] ReturnTashkeel(char[] letters, List<TashkeelLocation> tashkeelLocation)
        {
            char[] lettersWithTashkeel = new char[letters.Length + tashkeelLocation.Count];
            int letterWithTashkeelTracker = 0;
            for (int i = 0; i < letters.Length; i++)
            {
                lettersWithTashkeel[letterWithTashkeelTracker] = letters[i];
                letterWithTashkeelTracker++;
                foreach (TashkeelLocation hLocation in tashkeelLocation)
                {
                    if (hLocation.position == letterWithTashkeelTracker)
                    {
                        lettersWithTashkeel[letterWithTashkeelTracker] = hLocation.tashkeel;
                        letterWithTashkeelTracker++;
                    }
                }
            }
            return lettersWithTashkeel;
        }

        // PORTED_RVA: 0x8c933cc
        internal static string FixLine(string str)
        {
            string test = "";
            List<TashkeelLocation> tashkeelLocation;
            string originString = RemoveTashkeel(str, out tashkeelLocation);
            char[] lettersOrigin = originString.ToCharArray();
            char[] lettersFinal = originString.ToCharArray();

            for (int i = 0; i < lettersOrigin.Length; i++)
            {
                lettersOrigin[i] = (char)ArabicTable.ArabicMapper.Convert(lettersOrigin[i]);
            }

            for (int i = 0; i < lettersOrigin.Length; i++)
            {
                bool skip = false;
                if (lettersOrigin[i] == (char)IsolatedArabicLetters.Lam && i < lettersOrigin.Length - 1)
                {
                    if (lettersOrigin[i + 1] == (char)IsolatedArabicLetters.AlefMaksoor)
                    {
                        lettersOrigin[i] = (char)0xFEF7;
                        lettersFinal[i + 1] = (char)0xFFFF;
                        skip = true;
                    }
                    else if (lettersOrigin[i + 1] == (char)IsolatedArabicLetters.Alef)
                    {
                        lettersOrigin[i] = (char)0xFEF9;
                        lettersFinal[i + 1] = (char)0xFFFF;
                        skip = true;
                    }
                    else if (lettersOrigin[i + 1] == (char)IsolatedArabicLetters.AlefHamza)
                    {
                        lettersOrigin[i] = (char)0xFEF5;
                        lettersFinal[i + 1] = (char)0xFFFF;
                        skip = true;
                    }
                    else if (lettersOrigin[i + 1] == (char)IsolatedArabicLetters.AlefMad)
                    {
                        lettersOrigin[i] = (char)0xFEF3;
                        lettersFinal[i + 1] = (char)0xFFFF;
                        skip = true;
                    }
                }

                if (!IsIgnoredCharacter(lettersOrigin[i]))
                {
                    if (IsMiddleLetter(lettersOrigin, i))
                    {
                        lettersFinal[i] = (char)(lettersOrigin[i] + 3);
                    }
                    else if (IsFinishingLetter(lettersOrigin, i))
                    {
                        lettersFinal[i] = (char)(lettersOrigin[i] + 1);
                    }
                    else if (IsLeadingLetter(lettersOrigin, i))
                    {
                        lettersFinal[i] = (char)(lettersOrigin[i] + 2);
                    }
                }

                test += Convert.ToString(lettersOrigin[i], 16) + " ";
                if (skip)
                {
                    i++;
                }

                if (useHinduNumbers)
                {
                    if (lettersOrigin[i] == '0') lettersFinal[i] = (char)0x0660;
                    else if (lettersOrigin[i] == '1') lettersFinal[i] = (char)0x0661;
                    else if (lettersOrigin[i] == '2') lettersFinal[i] = (char)0x0662;
                    else if (lettersOrigin[i] == '3') lettersFinal[i] = (char)0x0663;
                    else if (lettersOrigin[i] == '4') lettersFinal[i] = (char)0x0664;
                    else if (lettersOrigin[i] == '5') lettersFinal[i] = (char)0x0665;
                    else if (lettersOrigin[i] == '6') lettersFinal[i] = (char)0x0666;
                    else if (lettersOrigin[i] == '7') lettersFinal[i] = (char)0x0667;
                    else if (lettersOrigin[i] == '8') lettersFinal[i] = (char)0x0668;
                    else if (lettersOrigin[i] == '9') lettersFinal[i] = (char)0x0669;
                }
            }

            if (showTashkeel)
            {
                lettersFinal = ReturnTashkeel(lettersFinal, tashkeelLocation);
            }

            List<char> list = new List<char>();
            List<char> numberList = new List<char>();

            for (int i = lettersFinal.Length - 1; i >= 0; i--)
            {
                if (char.IsPunctuation(lettersFinal[i]) && i > 0 && i < lettersFinal.Length - 1 &&
                    (char.IsPunctuation(lettersFinal[i - 1]) || char.IsPunctuation(lettersFinal[i + 1])))
                {
                    if (lettersFinal[i] == '(') list.Add(')');
                    else if (lettersFinal[i] == ')') list.Add('(');
                    else if (lettersFinal[i] == '<') list.Add('>');
                    else if (lettersFinal[i] == '>') list.Add('<');
                    else if (lettersFinal[i] == '[') list.Add(']');
                    else if (lettersFinal[i] == ']') list.Add('[');
                    else if (lettersFinal[i] != (char)0xFFFF) list.Add(lettersFinal[i]);
                }
                else if (lettersFinal[i] == ' ' && i > 0 && i < lettersFinal.Length - 1 &&
                    (char.IsLower(lettersFinal[i - 1]) || char.IsUpper(lettersFinal[i - 1]) || char.IsNumber(lettersFinal[i - 1])) &&
                    (char.IsLower(lettersFinal[i + 1]) || char.IsUpper(lettersFinal[i + 1]) || char.IsNumber(lettersFinal[i + 1])))
                {
                    numberList.Add(lettersFinal[i]);
                }
                else if (char.IsNumber(lettersFinal[i]) || char.IsLower(lettersFinal[i]) ||
                    char.IsUpper(lettersFinal[i]) || char.IsSymbol(lettersFinal[i]) ||
                    char.IsPunctuation(lettersFinal[i]))
                {
                    if (lettersFinal[i] == '(') numberList.Add(')');
                    else if (lettersFinal[i] == ')') numberList.Add('(');
                    else if (lettersFinal[i] == '<') numberList.Add('>');
                    else if (lettersFinal[i] == '>') numberList.Add('<');
                    else if (lettersFinal[i] == '[') list.Add(']');
                    else if (lettersFinal[i] == ']') list.Add('[');
                    else numberList.Add(lettersFinal[i]);
                }
                else if (lettersFinal[i] >= (char)0xD800 && lettersFinal[i] <= (char)0xDFFF)
                {
                    numberList.Add(lettersFinal[i]);
                }
                else
                {
                    if (numberList.Count > 0)
                    {
                        for (int j = 0; j < numberList.Count; j++)
                        {
                            list.Add(numberList[numberList.Count - 1 - j]);
                        }
                        numberList.Clear();
                    }
                    if (lettersFinal[i] != (char)0xFFFF)
                    {
                        list.Add(lettersFinal[i]);
                    }
                }
            }

            if (numberList.Count > 0)
            {
                for (int j = 0; j < numberList.Count; j++)
                {
                    list.Add(numberList[numberList.Count - 1 - j]);
                }
                numberList.Clear();
            }

            lettersFinal = new char[list.Count];
            for (int i = 0; i < lettersFinal.Length; i++)
            {
                lettersFinal[i] = list[i];
            }
            str = new string(lettersFinal);
            return str;
        }

        // PORTED_RVA: 0x8c9644c
        internal static bool IsIgnoredCharacter(char ch)
        {
            bool isPunctuation = char.IsPunctuation(ch);
            bool isNumber = char.IsNumber(ch);
            bool isLower = char.IsLower(ch);
            bool isUpper = char.IsUpper(ch);
            bool isSymbol = char.IsSymbol(ch);
            bool isPersianCharacter = ch == (char)0xFB56 || ch == (char)0xFB7A || ch == (char)0xFB8A || ch == (char)0xFB92 || ch == (char)0xFB8E;
            bool isPresentationFormB = ch <= (char)0xFEFF && ch >= (char)0xFE70;
            bool isAcceptableCharacter = isPresentationFormB || isPersianCharacter || ch == (char)0xFBFC;
            return isPunctuation || isNumber || isLower || isUpper || isSymbol || !isAcceptableCharacter || ch == 'a' || ch == '>' || ch == '<' || ch == (char)0x061B;
        }

        // PORTED_RVA: 0x8c969a8
        internal static bool IsLeadingLetter(char[] letters, int index)
        {
            bool lettersThatCannotBeBeforeALeadingLetter =
                index == 0 ||
                letters[index - 1] == ' ' ||
                letters[index - 1] == '*' ||
                letters[index - 1] == 'A' ||
                char.IsPunctuation(letters[index - 1]) ||
                letters[index - 1] == '>' ||
                letters[index - 1] == '<' ||
                letters[index - 1] == (char)IsolatedArabicLetters.Alef ||
                letters[index - 1] == (char)IsolatedArabicLetters.Dal ||
                letters[index - 1] == (char)IsolatedArabicLetters.Thal ||
                letters[index - 1] == (char)IsolatedArabicLetters.Ra2 ||
                letters[index - 1] == (char)IsolatedArabicLetters.Zeen ||
                letters[index - 1] == (char)IsolatedArabicLetters.PersianZe ||
                letters[index - 1] == (char)IsolatedArabicLetters.AlefHamza ||
                letters[index - 1] == (char)IsolatedArabicLetters.AlefMaksoor ||
                letters[index - 1] == (char)IsolatedArabicLetters.AlefMad ||
                letters[index - 1] == (char)IsolatedArabicLetters.Waw ||
                letters[index - 1] == (char)IsolatedArabicLetters.WawHamza;

            bool lettersThatCannotBeALeadingLetter =
                letters[index] != ' ' &&
                letters[index] != (char)IsolatedArabicLetters.Dal &&
                letters[index] != (char)IsolatedArabicLetters.Thal &&
                letters[index] != (char)IsolatedArabicLetters.Ra2 &&
                letters[index] != (char)IsolatedArabicLetters.Zeen &&
                letters[index] != (char)IsolatedArabicLetters.PersianZe &&
                letters[index] != (char)IsolatedArabicLetters.Alef &&
                letters[index] != (char)IsolatedArabicLetters.AlefHamza &&
                letters[index] != (char)IsolatedArabicLetters.AlefMaksoor &&
                letters[index] != (char)IsolatedArabicLetters.AlefMad &&
                letters[index] != (char)IsolatedArabicLetters.WawHamza &&
                letters[index] != (char)IsolatedArabicLetters.Waw &&
                letters[index] != (char)IsolatedArabicLetters.Hamza;

            bool lettersThatCannotBeAfterLeadingLetter =
                index < letters.Length - 1 &&
                letters[index + 1] != ' ' &&
                !char.IsPunctuation(letters[index + 1]) &&
                !char.IsNumber(letters[index + 1]) &&
                !char.IsSymbol(letters[index + 1]) &&
                !char.IsLower(letters[index + 1]) &&
                !char.IsUpper(letters[index + 1]) &&
                letters[index + 1] != (char)IsolatedArabicLetters.Hamza;

            return lettersThatCannotBeBeforeALeadingLetter && lettersThatCannotBeALeadingLetter && lettersThatCannotBeAfterLeadingLetter;
        }

        // PORTED_RVA: 0x8c96890
        internal static bool IsFinishingLetter(char[] letters, int index)
        {
            bool lettersThatCannotBeBeforeAFinishingLetter =
                index != 0 &&
                letters[index - 1] != ' ' &&
                letters[index - 1] != (char)IsolatedArabicLetters.Dal &&
                letters[index - 1] != (char)IsolatedArabicLetters.Thal &&
                letters[index - 1] != (char)IsolatedArabicLetters.Ra2 &&
                letters[index - 1] != (char)IsolatedArabicLetters.Zeen &&
                letters[index - 1] != (char)IsolatedArabicLetters.PersianZe &&
                letters[index - 1] != (char)IsolatedArabicLetters.Alef &&
                letters[index - 1] != (char)IsolatedArabicLetters.AlefHamza &&
                letters[index - 1] != (char)IsolatedArabicLetters.AlefMaksoor &&
                letters[index - 1] != (char)IsolatedArabicLetters.AlefMad &&
                letters[index - 1] != (char)IsolatedArabicLetters.WawHamza &&
                letters[index - 1] != (char)IsolatedArabicLetters.Waw &&
                letters[index - 1] != (char)IsolatedArabicLetters.Hamza &&
                !char.IsPunctuation(letters[index - 1]) &&
                letters[index - 1] != '>' &&
                letters[index - 1] != '<';

            bool lettersThatCannotBeFinishingLetters =
                letters[index] != ' ' &&
                letters[index] != (char)IsolatedArabicLetters.Hamza;

            return lettersThatCannotBeBeforeAFinishingLetter && lettersThatCannotBeFinishingLetters;
        }

        // PORTED_RVA: 0x8c9659c
        internal static bool IsMiddleLetter(char[] letters, int index)
        {
            bool lettersThatCannotBeMiddleLetters =
                index != 0 &&
                letters[index] != (char)IsolatedArabicLetters.Alef &&
                letters[index] != (char)IsolatedArabicLetters.Dal &&
                letters[index] != (char)IsolatedArabicLetters.Thal &&
                letters[index] != (char)IsolatedArabicLetters.Ra2 &&
                letters[index] != (char)IsolatedArabicLetters.Zeen &&
                letters[index] != (char)IsolatedArabicLetters.PersianZe &&
                letters[index] != (char)IsolatedArabicLetters.Waw &&
                letters[index] != (char)IsolatedArabicLetters.AlefMad &&
                letters[index] != (char)IsolatedArabicLetters.AlefHamza &&
                letters[index] != (char)IsolatedArabicLetters.AlefMaksoor &&
                letters[index] != (char)IsolatedArabicLetters.WawHamza &&
                letters[index] != (char)IsolatedArabicLetters.Hamza;

            bool lettersThatCannotBeBeforeMiddleCharacters =
                index != 0 &&
                letters[index - 1] != (char)IsolatedArabicLetters.Alef &&
                letters[index - 1] != (char)IsolatedArabicLetters.Dal &&
                letters[index - 1] != (char)IsolatedArabicLetters.Thal &&
                letters[index - 1] != (char)IsolatedArabicLetters.Ra2 &&
                letters[index - 1] != (char)IsolatedArabicLetters.Zeen &&
                letters[index - 1] != (char)IsolatedArabicLetters.PersianZe &&
                letters[index - 1] != (char)IsolatedArabicLetters.Waw &&
                letters[index - 1] != (char)IsolatedArabicLetters.AlefMad &&
                letters[index - 1] != (char)IsolatedArabicLetters.AlefHamza &&
                letters[index - 1] != (char)IsolatedArabicLetters.AlefMaksoor &&
                letters[index - 1] != (char)IsolatedArabicLetters.WawHamza &&
                letters[index - 1] != (char)IsolatedArabicLetters.Hamza &&
                !char.IsPunctuation(letters[index - 1]) &&
                letters[index - 1] != '>' &&
                letters[index - 1] != '<' &&
                letters[index - 1] != ' ' &&
                letters[index - 1] != '*';

            bool lettersThatCannotBeAfterMiddleCharacters =
                index < letters.Length - 1 &&
                letters[index + 1] != ' ' &&
                letters[index + 1] != '\r' &&
                letters[index + 1] != (char)IsolatedArabicLetters.Hamza &&
                !char.IsNumber(letters[index + 1]) &&
                !char.IsSymbol(letters[index + 1]) &&
                !char.IsPunctuation(letters[index + 1]);

            if (lettersThatCannotBeAfterMiddleCharacters && lettersThatCannotBeBeforeMiddleCharacters && lettersThatCannotBeMiddleLetters)
            {
                if (char.IsPunctuation(letters[index + 1]))
                {
                    return false;
                }
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8c96c74
        public RTLFixerTool()
        {
        }
    }
}
