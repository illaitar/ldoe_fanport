// PORTED_CLASS: Assets.Core.Game.Dialogs.EventCalendar.Events.CalendarPanel.AllEventsPanelDateConverter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.EventCalendar.Events.CalendarPanel
{
    public class AllEventsPanelDateConverter
    {
        private readonly DateFormatDescription _description;

        // PORTED_RVA: 0x51cf7ec
        public AllEventsPanelDateConverter(IDictionary<string, object> descrNode)
        {
            _description = new DateFormatDescription(descrNode);
        }

        // PORTED_RVA: 0x51cf960
        public string ConvertToString(DateTime dateTime)
        {
            string pattern = _description.GetDatePatternForLanguage(LocalizationManager.CurrentLanguage);
            return dateTime.ToString(pattern, CultureInfo.InvariantCulture);
        }
    }
}
