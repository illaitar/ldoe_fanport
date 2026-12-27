// PORTED_CLASS: Utils.TextHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Utils
{
    public static class TextHelper
    {
        private delegate string TimeConvertFunc(global::System.TimeSpan dateTime, bool year, bool month, bool day, bool hour, bool min, bool sec);

        public const long Hour = 3600000L;
        public const string WeaponModsFormatStr = "<size=0%>.</size><voffset=-0.7em><cspace=-0.25em><size=292%>{0}</size></cspace></voffset>";
        public const string WeaponModFormatStr = "<color=#{0}>{1}</color>";
        public const char WeaponModItemChar = '\u002e';
        private const char _c1 = '\u0000';
        private const char _c2 = '\u0020';
        private const string _s1 = "\\n";
        private const string _s2 = "\n";
        private const string _s3 = "\\r";
        private const string _s4 = "\r";
        private const string _s5 = "\\t";
        private const string _s6 = "\t";
        private const string _s7 = " ";
        private static readonly char[] _nameBadSymbols;
        private static readonly char[] _clanNameBadSymbols;
        private static readonly char[] _syncTextBadSymbols;
        private static global::System.DateTime _origin;
        private static string _uiWeightUnitsDescription;
        private const float _poundToKilogram = 0.453592f;
        private const string _s8 = "0";
        private const string _s9 = "time_seconds";
        private const string _s10 = "time_minutes";
        private const string _s11 = "time_hours";
        private const string _s12 = "time_days";
        private static global::System.Text.StringBuilder _stringBuilder;
        private const string _s13 = "{2}:";
        private const string _s14 = "{3}";
        private const string _s15 = "{1}:";
        private const string _s16 = "{2}";
        private const string _s17 = "{0}:";
        private const string _s18 = "{1}";
        private const string _s21 = "{3}.";
        private const string _s22 = "{4}";
        private static string[] ThouLetters;
        private static string[] HundLetters;
        private static string[] TensLetters;
        private static string[] OnesLetters;
        private const string _s19 = "(";
        private const string _s20 = ")";
        private static global::System.Collections.Generic.List<string> _languagesWithMMDDPattern;
        private static readonly string[] _shortNumberNames;

        // PORTED_RVA: 0x9e778f8
        static TextHelper()
        {
            _nameBadSymbols = new char[] { ' ', '\t', '\r', '\n' };
            _clanNameBadSymbols = new char[] { '\t', '\r', '\n' };
            _syncTextBadSymbols = new char[] { '\t', '\r', '\n' };
            _origin = new global::System.DateTime(1970, 1, 1, 0, 0, 0, 0, new global::System.Globalization.GregorianCalendar(), global::System.DateTimeKind.Utc);
            _uiWeightUnitsDescription = "ui_weight_units_description";
            _stringBuilder = new global::System.Text.StringBuilder();
            ThouLetters = new string[] { "", "M", "MM", "MMM" };
            HundLetters = new string[] { "", "C", "CC", "CCC", "CD", "D", "DC", "DCC", "DCCC", "CM" };
            TensLetters = new string[] { "", "X", "XX", "XXX", "XL", "L", "LX", "LXX", "LXXX", "XC" };
            OnesLetters = new string[] { "", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX" };
            _languagesWithMMDDPattern = new global::System.Collections.Generic.List<string> { "English", "Chinese", "Chinese_HK", "Korean", "Japanese" };
            _shortNumberNames = new string[] { "", "k", "M", "B", "T", "q", "Q", "s", "S", "O", "N", "d", "U", "D" };
        }

        // PORTED_RVA: 0x9e7204c
        public static string LocalizeMass(float kilograms)
        {
            float value = global::I2.Loc.LocalizationManager.CurrentLanguageCode.Substring(0, 2) == "en"
                ? kilograms / _poundToKilogram
                : kilograms;
            return string.Format("{0:N2} {1}", value, global::I2.Loc.LocalizationManager.GetTermTranslation(_uiWeightUnitsDescription));
        }

        // PORTED_RVA: 0x9e721b4
        public static char CorrectChar(global::TMPro.TMP_FontAsset font, char addedChar, bool searchFallbacks)
        {
            return font.HasCharacter(addedChar, searchFallbacks, false) ? addedChar : _c1;
        }

        // PORTED_RVA: 0x9e721e4
        public static char CorrectChar(global::UnityEngine.Font font, char addedChar)
        {
            return font.HasCharacter(addedChar) ? addedChar : _c1;
        }

        // PORTED_RVA: 0x9e7220c
        public static string CorrectString(object font, string baseString, bool searchFallbacks = false)
        {
            char ch = _c1;
            string text = string.Empty;
            if (!string.IsNullOrEmpty(baseString))
            {
                global::UnityEngine.Font unityFont = font as global::UnityEngine.Font;
                if (unityFont != null)
                {
                    for (int i = 0; i < baseString.Length; i++)
                    {
                        ch = CorrectChar(unityFont, baseString[i]);
                        text += ch.ToString();
                    }
                }
                else
                {
                    global::TMPro.TMP_FontAsset tmpFont = (global::TMPro.TMP_FontAsset)font;
                    for (int i = 0; i < baseString.Length; i++)
                    {
                        ch = CorrectChar(tmpFont, baseString[i], searchFallbacks);
                        text += ch.ToString();
                    }
                }
                text = StringReplace(text, _s1);
                text = StringReplace(text, _s2);
                text = StringReplace(text, _s3);
                text = StringReplace(text, _s4);
                text = StringReplace(text, _s5);
                text = StringReplace(text, _s6);
                int spaceCount = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == _c2)
                    {
                        spaceCount++;
                    }
                }
                if (baseString.Length == spaceCount)
                {
                    text = string.Empty;
                }
            }
            return text;
        }

        // PORTED_RVA: 0x9e72620
        public static string CorrectName(object font, string baseString, bool searchFallbacks = false)
        {
            char ch = _c1;
            string text = string.Empty;
            if (!string.IsNullOrEmpty(baseString))
            {
                global::UnityEngine.Font unityFont = font as global::UnityEngine.Font;
                if (unityFont != null)
                {
                    for (int i = 0; i < baseString.Length; i++)
                    {
                        ch = CorrectChar(unityFont, baseString[i]);
                        text += ch.ToString();
                    }
                }
                else
                {
                    global::TMPro.TMP_FontAsset tmpFont = (global::TMPro.TMP_FontAsset)font;
                    for (int i = 0; i < baseString.Length; i++)
                    {
                        ch = CorrectChar(tmpFont, baseString[i], searchFallbacks);
                        text += ch.ToString();
                    }
                }
                text = StringReplace(text, _s1);
                text = StringReplace(text, _s2);
                text = StringReplace(text, _s3);
                text = StringReplace(text, _s4);
                text = StringReplace(text, _s5);
                text = StringReplace(text, _s6);
                text = StringReplace(text, _s7);
                text = text.TrimEnd();
                text = new global::System.Text.RegularExpressions.Regex("<.*?>").Replace(text, string.Empty);
            }
            return text;
        }

        // PORTED_RVA: 0x9e729f8
        public static string CorrectClanName(object font, string baseString, bool searchFallbacks = false)
        {
            char ch = _c1;
            string text = string.Empty;
            if (!string.IsNullOrEmpty(baseString))
            {
                global::UnityEngine.Font unityFont = font as global::UnityEngine.Font;
                if (unityFont != null)
                {
                    for (int i = 0; i < baseString.Length; i++)
                    {
                        ch = CorrectChar(unityFont, baseString[i]);
                        text += ch.ToString();
                    }
                }
                else
                {
                    global::TMPro.TMP_FontAsset tmpFont = (global::TMPro.TMP_FontAsset)font;
                    for (int i = 0; i < baseString.Length; i++)
                    {
                        ch = CorrectChar(tmpFont, baseString[i], searchFallbacks);
                        text += ch.ToString();
                    }
                }
                text = StringReplace(text, _s1);
                text = StringReplace(text, _s2);
                text = StringReplace(text, _s3);
                text = StringReplace(text, _s4);
                text = StringReplace(text, _s5);
                text = StringReplace(text, _s6);
                text = FilterSpaces(text).TrimEnd();
            }
            return text;
        }

        // PORTED_RVA: 0x9e725b8
        public static string StringReplace(string inStr, string findStr)
        {
            while (inStr.Contains(findStr))
            {
                inStr = inStr.Replace(findStr, string.Empty);
            }
            return inStr;
        }

        // PORTED_RVA: 0x9e72df8
        public static string ParsTime(double seconds, bool minutesRequired = false)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(global::System.Math.Round(seconds));
            _stringBuilder.Length = 0;
            if (timeSpan.Days > 0)
            {
                _stringBuilder.Append(Translate(_s12));
                _stringBuilder.Append(timeSpan.Hours != 0 ? Translate(_s11) : string.Empty);
                _stringBuilder.Append(minutesRequired ? Translate(_s10) : string.Empty);
            }
            else if (timeSpan.Hours > 0)
            {
                _stringBuilder.Append(Translate(_s11));
                _stringBuilder.Append(timeSpan.Minutes != 0 ? Translate(_s10) : string.Empty);
            }
            else if (timeSpan.Minutes > 0)
            {
                _stringBuilder.Append(Translate(_s10));
                _stringBuilder.Append(timeSpan.Seconds != 0 ? Translate(_s9) : string.Empty);
            }
            else
            {
                _stringBuilder.Append(Translate(_s9));
            }
            return string.Format(_stringBuilder.ToString(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e734b4
        public static string ParsTimeOnlyMaxValue(double seconds)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(global::System.Math.Round(seconds));
            _stringBuilder.Length = 0;
            if (timeSpan.Days > 0)
            {
                _stringBuilder.Append(Translate(_s12));
            }
            else if (timeSpan.Hours > 0)
            {
                _stringBuilder.Append(Translate(_s11));
            }
            else if (timeSpan.Minutes > 0)
            {
                _stringBuilder.Append(Translate(_s10));
            }
            else
            {
                _stringBuilder.Append(Translate(_s9));
            }
            return string.Format(_stringBuilder.ToString(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e73934
        public static string ParsTimeWithoutSeconds(double seconds)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(global::System.Math.Round(seconds));
            _stringBuilder.Length = 0;
            if (timeSpan.Days > 0)
            {
                _stringBuilder.Append(Translate(_s12));
                _stringBuilder.Append(timeSpan.Hours != 0 ? Translate(_s11) : string.Empty);
            }
            else if (timeSpan.Hours > 0)
            {
                _stringBuilder.Append(Translate(_s11));
                _stringBuilder.Append(timeSpan.Minutes != 0 ? Translate(_s10) : string.Empty);
            }
            else if (timeSpan.Minutes > 0)
            {
                _stringBuilder.Append(Translate(_s10));
            }
            else
            {
                _stringBuilder.Append(Translate(_s9));
            }
            return string.Format(_stringBuilder.ToString(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e73e90
        public static string ParsTimeFull(double seconds)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(global::System.Math.Round(seconds));
            _stringBuilder.Length = 0;
            if (timeSpan.Days > 0)
            {
                _stringBuilder.Append(timeSpan.Days < 10 ? _s8 : string.Empty).Append(Translate(_s12));
            }
            if (timeSpan.Hours > 0 || _stringBuilder.Length > 0)
            {
                _stringBuilder.Append(timeSpan.Hours < 10 ? _s8 : string.Empty).Append(Translate(_s11));
            }
            if (timeSpan.Minutes > 0 || _stringBuilder.Length > 0)
            {
                _stringBuilder.Append(timeSpan.Minutes < 10 ? _s8 : string.Empty).Append(Translate(_s10));
            }
            _stringBuilder.Append(timeSpan.Seconds < 10 ? _s8 : string.Empty).Append(Translate(_s9));
            return string.Format(_stringBuilder.ToString(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e73434
        private static string Translate(string key)
        {
            return global::I2.Loc.LocalizationManager.GetTermTranslation(key);
        }

        // PORTED_RVA: 0x9e7455c
        public static string ParseTimeDigitsFromMilliseconds(double milliseconds, bool includeHours = false)
        {
            return ParseTimeDigits(global::System.TimeSpan.FromMilliseconds(milliseconds), includeHours);
        }

        // PORTED_RVA: 0x9e74be0
        public static string ParsTimeDigits(double seconds, bool includeHours = false)
        {
            return ParseTimeDigits(global::System.TimeSpan.FromSeconds(seconds), includeHours);
        }

        // PORTED_RVA: 0x9e745f8
        private static string ParseTimeDigits(global::System.TimeSpan time, bool includeHours = false)
        {
            _stringBuilder.Length = 0;
            if (time.Days > 0)
            {
                _stringBuilder
                    .Append(time.Days < 10 ? _s8 : string.Empty)
                    .Append(_s17)
                    .Append(time.Hours < 10 ? _s8 : string.Empty)
                    .Append(_s18);
            }
            else if (time.Hours > 0 || includeHours)
            {
                _stringBuilder
                    .Append(time.Hours < 10 ? _s8 : string.Empty)
                    .Append(_s15)
                    .Append(time.Minutes < 10 ? _s8 : string.Empty)
                    .Append(_s16);
            }
            else
            {
                _stringBuilder
                    .Append(time.Minutes < 10 ? _s8 : string.Empty)
                    .Append(_s13)
                    .Append(time.Seconds < 10 ? _s8 : string.Empty)
                    .Append(_s14);
            }
            return string.Format(_stringBuilder.ToString(), time.Days, time.Hours, time.Minutes, time.Seconds);
        }

        // PORTED_RVA: 0x9e74c7c
        public static string ParsTimeDigitsDaysInHours(double seconds)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(seconds);
            _stringBuilder.Length = 0;
            int totalHours = timeSpan.Hours + timeSpan.Days * 24;
            if (totalHours > 0)
            {
                _stringBuilder
                    .Append(totalHours < 10 ? _s8 : string.Empty)
                    .Append(_s17)
                    .Append(timeSpan.Minutes < 10 ? _s8 : string.Empty)
                    .Append(_s18);
            }
            else
            {
                _stringBuilder
                    .Append(timeSpan.Minutes < 10 ? _s8 : string.Empty)
                    .Append(_s15)
                    .Append(timeSpan.Seconds < 10 ? _s8 : string.Empty)
                    .Append(_s16);
            }
            return string.Format(_stringBuilder.ToString(), totalHours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e75010
        public static string ArabicToRoman(int arabic)
        {
            _stringBuilder.Length = 0;
            if (arabic >= 4000)
            {
                _stringBuilder
                    .Append(_s19)
                    .Append(ArabicToRoman(arabic / 1000))
                    .Append(_s20)
                    .Append(ArabicToRoman(arabic % 1000));
            }
            else
            {
                int num = arabic / 1000;
                _stringBuilder.Append(ThouLetters[num]);
                arabic %= 1000;
                num = arabic / 100;
                _stringBuilder.Append(HundLetters[num]);
                arabic %= 100;
                num = arabic / 10;
                _stringBuilder.Append(TensLetters[num]);
                arabic %= 10;
                _stringBuilder.Append(OnesLetters[arabic]);
            }
            return _stringBuilder.ToString();
        }

        // PORTED_RVA: 0x9e752a0
        public static string ParsTimeDigitsFull(double seconds)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(seconds);
            _stringBuilder.Length = 0;
            if (timeSpan.Days > 0)
            {
                _stringBuilder.Append(timeSpan.Days < 10 ? _s8 : string.Empty).Append(_s17);
            }
            if (timeSpan.Hours > 0 || _stringBuilder.Length > 0)
            {
                _stringBuilder.Append(timeSpan.Hours < 10 ? _s8 : string.Empty).Append(_s15);
            }
            _stringBuilder.Append(timeSpan.Minutes < 10 ? _s8 : string.Empty).Append(_s13);
            _stringBuilder.Append(timeSpan.Seconds < 10 ? _s8 : string.Empty).Append(_s14);
            return string.Format(_stringBuilder.ToString(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e7580c
        public static string ParsTimeSecondsDeciseconds(double seconds)
        {
            global::System.TimeSpan timeSpan = global::System.TimeSpan.FromSeconds(seconds);
            int milliseconds = timeSpan.Milliseconds;
            _stringBuilder.Length = 0;
            _stringBuilder.Append(_s21).Append(_s22);
            return string.Format(_stringBuilder.ToString(), timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds, milliseconds / 100);
        }

        // PORTED_RVA: 0x9e75b64
        private static global::System.TimeSpan RoundUp(global::System.TimeSpan original, global::Utils.ShowedTime time)
        {
            global::System.TimeSpan step;
            if ((time & global::Utils.ShowedTime.Seconds) != 0)
            {
                step = global::System.TimeSpan.FromSeconds(1.0);
            }
            else if ((time & global::Utils.ShowedTime.Minutes) != 0)
            {
                step = global::System.TimeSpan.FromMinutes(1.0);
            }
            else if ((time & global::Utils.ShowedTime.Hours) != 0)
            {
                step = global::System.TimeSpan.FromHours(1.0);
            }
            else if ((time & global::Utils.ShowedTime.Days) != 0)
            {
                step = global::System.TimeSpan.FromDays(1.0);
            }
            else if ((time & global::Utils.ShowedTime.Months) != 0)
            {
                step = global::System.TimeSpan.FromDays(30.0);
            }
            else
            {
                step = global::System.TimeSpan.FromDays(365.0);
            }
            long count = step.Ticks != 0 ? (step.Ticks + original.Ticks - 1L) / step.Ticks : 0L;
            return new global::System.TimeSpan(count * step.Ticks);
        }

        // PORTED_RVA: 0x9e75c88
        public static string ParseTimeFromSeconds(double seconds, global::Utils.ParseTimeSettings settings = default)
        {
            if (settings.Equals(default(global::Utils.ParseTimeSettings)))
            {
                settings = global::Utils.ParseTimeSettings.Default;
            }
            global::System.TimeSpan timeSpan = seconds >= global::System.TimeSpan.MaxValue.TotalSeconds
                ? global::System.TimeSpan.MaxValue
                : global::System.TimeSpan.FromSeconds(seconds);
            if (settings.RoundUp)
            {
                timeSpan = RoundUp(timeSpan, settings.Time);
            }
            bool showPrevious = false;
            bool showAnyway = settings.ShowAnyway;
            global::Utils.ShowedTime time = settings.Time;

            bool CheckShow(bool laysInTimePeriod, global::Utils.ShowedTime showedTime)
            {
                if (showPrevious && !laysInTimePeriod && !showAnyway)
                {
                    return false;
                }
                return (showedTime & ~time) == 0;
            }

            TimeConvertFunc timeConvertFunc = settings.Format switch
            {
                global::Utils.TimeFormat.Words => TimeAsWords,
                global::Utils.TimeFormat.DigitalDots => TimeAsDigitalDots,
                global::Utils.TimeFormat.DotDate => TimeAsDotDate,
                _ => TimeAsWords
            };

            bool s = time.HasFlag(global::Utils.ShowedTime.Seconds);
            showPrevious = s;
            bool min = CheckShow(timeSpan.TotalMinutes > 1.0, global::Utils.ShowedTime.Minutes);
            showPrevious |= min;
            bool h = CheckShow(timeSpan.TotalHours > 1.0, global::Utils.ShowedTime.Hours);
            showPrevious |= h;
            bool d = CheckShow(timeSpan.TotalDays > 1.0, global::Utils.ShowedTime.Days);
            showPrevious |= d;
            bool m = CheckShow(timeSpan.TotalDays > 30.0, global::Utils.ShowedTime.Months);
            showPrevious |= m;
            bool y = CheckShow(timeSpan.TotalDays > 365.0, global::Utils.ShowedTime.Years);
            return timeConvertFunc(timeSpan, y, m, d, h, min, s);
        }

        // PORTED_RVA: 0x9e7619c
        public static string ParseTimeFromMillisecond(double ts, global::Utils.ParseTimeSettings settings = default)
        {
            return ParseTimeFromSeconds(ts / 1000.0, settings);
        }

        // PORTED_RVA: 0x9e76218
        private static string TimeAsWords(global::System.TimeSpan timeSpan, bool y, bool m, bool d, bool h, bool min, bool s)
        {
            _stringBuilder.Clear();
            if (d)
            {
                _stringBuilder.Append(Translate(_s12));
            }
            if (h)
            {
                _stringBuilder.Append(Translate(_s11));
            }
            if (min)
            {
                _stringBuilder.Append(Translate(_s10));
            }
            if (s)
            {
                _stringBuilder.Append(Translate(_s9));
            }
            return string.Format(_stringBuilder.ToString(), (int)timeSpan.TotalDays, timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
        }

        // PORTED_RVA: 0x9e76608
        private static string TimeAsDigitalDots(global::System.TimeSpan dt, bool y, bool m, bool d, bool h, bool min, bool s)
        {
            _stringBuilder.Clear();
            if (h)
            {
                _stringBuilder.Append(string.Format("{0:00}", global::System.Math.Floor(dt.TotalHours)));
                if (min)
                {
                    _stringBuilder.Append(":");
                }
            }
            if (min)
            {
                _stringBuilder.Append(string.Format("{0:00}", dt.Minutes));
                if (s)
                {
                    _stringBuilder.Append(":");
                }
            }
            if (s)
            {
                _stringBuilder.Append(string.Format("{0:00}", dt.Seconds));
            }
            return _stringBuilder.ToString();
        }

        // PORTED_RVA: 0x9e76944
        private static string TimeAsDotDate(global::System.TimeSpan dt, bool y, bool m, bool d, bool h, bool min, bool s)
        {
            _stringBuilder.Clear();
            if (d)
            {
                _stringBuilder.Append("dd");
                if (m)
                {
                    _stringBuilder.Append(".");
                }
            }
            if (m)
            {
                _stringBuilder.Append("MM");
                if (y)
                {
                    _stringBuilder.Append(".");
                }
            }
            if (y)
            {
                _stringBuilder.Append("yy");
            }
            return (new global::System.DateTime(1970, 1, 1) + dt).ToString(_stringBuilder.ToString());
        }

        // PORTED_RVA: 0x9e72d54
        public static string FilterSpaces(string input)
        {
            return new global::System.Text.RegularExpressions.Regex("\\s+", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase).Replace(input, _s7);
        }

        // PORTED_RVA: 0x9e76bbc
        public static string SplitNumberByThousands(long number)
        {
            global::System.Collections.Generic.List<char> list = new global::System.Collections.Generic.List<char>();
            string text = number.ToString();
            int counter = 3;
            for (int i = text.Length - 1; i >= 0; i--)
            {
                list.Add(text[i]);
                counter--;
                if (i != 0 && counter == 0)
                {
                    list.Add(_c2);
                    counter = 3;
                }
            }
            list.Reverse();
            return new string(list.ToArray());
        }

        // PORTED_RVA: 0x9e76da4
        public static string IndexToString(long index)
        {
            _stringBuilder.Length = 0;
            if (index < 100)
            {
                _stringBuilder.Append(_s8);
                if (index < 10)
                {
                    _stringBuilder.Append(_s8);
                }
            }
            _stringBuilder.Append(index);
            return _stringBuilder.ToString();
        }

        // PORTED_RVA: 0x9e76ed4
        public static char ValidateSyncNameInput(global::TMPro.TMP_FontAsset font, string text, int charIndex, char addedChar)
        {
            return ValidateSyncInput(_nameBadSymbols, font, text, charIndex, addedChar);
        }

        // PORTED_RVA: 0x9e7703c
        public static char ValidateSyncClanNameInput(global::TMPro.TMP_FontAsset font, string text, int charIndex, char addedChar)
        {
            return ValidateSyncInput(_clanNameBadSymbols, font, text, charIndex, addedChar);
        }

        // PORTED_RVA: 0x9e770c4
        public static char ValidateSyncTextInput(global::TMPro.TMP_FontAsset font, string text, int charIndex, char addedChar)
        {
            return ValidateSyncInput(_syncTextBadSymbols, font, text, charIndex, addedChar);
        }

        // PORTED_RVA: 0x9e7714c
        public static char ValidateSyncSearchInput(global::TMPro.TMP_FontAsset font, char addedChar)
        {
            if (_syncTextBadSymbols.Contains(addedChar))
            {
                return _c1;
            }
            return CorrectChar(font, addedChar, true);
        }

        // PORTED_RVA: 0x9e76f5c
        private static char ValidateSyncInput(char[] badSymbols, global::TMPro.TMP_FontAsset font, string text, int charIndex, char addedChar)
        {
            if (charIndex == 0 && (addedChar == _c2 || text.Length > 0))
            {
                return _c1;
            }
            if (badSymbols.Contains(addedChar))
            {
                return _c1;
            }
            return CorrectChar(font, addedChar, true);
        }

        // PORTED_RVA: 0x9e77208
        public static string ParseTimeFromMilliseconds(double ts, string format)
        {
            return ParseTimeFromSeconds(ts / 1000.0, format);
        }

        // PORTED_RVA: 0x9e77274
        public static string ParseTimeFromSeconds(double seconds, string format)
        {
            double adjusted = seconds + 1.0;
            global::System.TimeSpan timeSpan = adjusted >= global::System.TimeSpan.MaxValue.TotalSeconds
                ? global::System.TimeSpan.MaxValue
                : global::System.TimeSpan.FromSeconds(adjusted);
            return (new global::System.DateTime(1970, 1, 1, new global::System.Globalization.GregorianCalendar()) + timeSpan).ToString(format);
        }

        // PORTED_RVA: 0x9e773d0
        public static string FormatNumberToShortName(long value, int digits = 2)
        {
            float num = value;
            int index = 0;
            if (value >= 1000)
            {
                do
                {
                    num /= 1000f;
                    index++;
                }
                while (num >= 1000f);
            }
            return string.Format("{0}{1}", global::System.Math.Round(num, digits), _shortNumberNames[index]);
        }

        // PORTED_RVA: 0x9e77548
        public static string NoParseText(string str)
        {
            if (str != null)
            {
                str = str.Replace("/noparse", "\\noparse");
            }
            if (string.IsNullOrEmpty(str))
            {
                return "";
            }
            return "<noparse>" + str + "</noparse>";
        }

        // PORTED_RVA: 0x9e77624
        public static string NoParseBattleTag(string name, long index, string indexColor = default)
        {
            return NoParseBattleTag(name, IndexToString(index), indexColor);
        }

        // PORTED_RVA: 0x9e77698
        public static string NoParseBattleTag(string name, string index, string indexColor = default)
        {
            if (indexColor != null)
            {
                return string.Concat(NoParseText(name), "<color=", indexColor, ">#", index, "</color>");
            }
            return NoParseText(name) + "#" + index;
        }

        // PORTED_RVA: 0x9e7787c
        public static string BattleTag(string name, long index)
        {
            return string.Format("{0}#{1}", name, index);
        }
    }
}
