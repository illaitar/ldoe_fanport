// PORTED_CLASS: Framework.Legacy.Utility.TimeFormatter.ITimeFormatter
// PORTED_CLASS: Framework.Legacy.Utility.TimeFormatter.TimeFormatter
using System;

namespace Framework.Legacy.Utility.TimeFormatter
{
    public interface ITimeFormatter
    {
    }

    public class TimeFormatter : ITimeFormatter
    {
        private readonly string _format;

        // PORTED_RVA: 0x891abf8
        public TimeFormatter(string format)
        {
            _format = format;
        }

        // PORTED_RVA: 0x891ac28
        public override string ToString()
        {
            return DateTime.Now.ToString(_format);
        }
    }
}
