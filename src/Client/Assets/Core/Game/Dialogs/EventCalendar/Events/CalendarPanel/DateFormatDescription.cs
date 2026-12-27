// PORTED_CLASS: Assets.Core.Game.Dialogs.EventCalendar.Events.CalendarPanel.DateFormatDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.EventCalendar.Events.CalendarPanel
{
    public class DateFormatDescription
    {
        public readonly string DefaultPattern;

        // PORTED_RVA: 0x51d0210
        public List<string> LanguagesWithDdMmPattern { get; }

        // PORTED_RVA: 0x51d0218
        public List<string> LanguagesWithMmDdPattern { get; }

        // PORTED_RVA: 0x51cf864
        public DateFormatDescription(IDictionary<string, object> descrNode)
        {
            LanguagesWithDdMmPattern = descrNode.GetStringList("languages_with_ddmm_pattern");
            LanguagesWithMmDdPattern = descrNode.GetStringList("languages_with_mmdd_pattern");
            DefaultPattern = descrNode.GetString("default_pattern", string.Empty);
        }

        // PORTED_RVA: 0x51cfa50
        public string GetDatePatternForLanguage(string language)
        {
            if (LanguagesWithDdMmPattern.Contains(language))
            {
                return "dd/MM";
            }

            if (LanguagesWithMmDdPattern.Contains(language))
            {
                return "MM/dd";
            }

            return DefaultPattern;
        }
    }
}
