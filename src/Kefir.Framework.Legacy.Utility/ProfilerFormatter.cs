// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFormatter.IProfilerFormatter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFormatter.ProfilerFormatter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFormatter.SimpleProfilerFormatter
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Utility.TimeFormatter;

namespace Framework.Legacy.Utility.ProfilerFormatter
{
    public interface IProfilerFormatter
    {
    }

    public abstract class ProfilerFormatter : IProfilerFormatter
    {
        // PORTED_RVA: 0x891b2bc
        protected ProfilerFormatter()
        {
        }
    }

    public class SimpleProfilerFormatter : ProfilerFormatter
    {
        private readonly IDictionary<string, string> _args = new Dictionary<string, string>
        {
            { "{time}", "{0}" },
            { "{app_name}", "{1}" },
            { "{process}", "{2}" },
            { "{version}", "{3}" },
            { "{environment}", "{4}" },
            { "{source}", "{5}" },
            { "{category}", "{6}" },
            { "{label}", "{7}" },
            { "{elapsed_time}", "{8}" },
        };
        private readonly string _format;
        private readonly ITimeFormatter _timeFormatter;

        // PORTED_RVA: 0x891b2c4
        public SimpleProfilerFormatter(string format, ITimeFormatter timeFormatter)
        {
            _format = Replace(format);
            _timeFormatter = timeFormatter;
        }

        // PORTED_RVA: 0x891b5d4
        private string Replace(string format)
        {
            StringBuilder sb = new StringBuilder(format);
            foreach (KeyValuePair<string, string> pair in _args)
            {
                sb.Replace(pair.Key, pair.Value);
            }
            return sb.ToString();
        }
    }
}
