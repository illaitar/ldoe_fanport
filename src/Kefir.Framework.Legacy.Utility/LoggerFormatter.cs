// PORTED_CLASS: Framework.Legacy.Utility.LoggerFormatter.ILoggerFormatter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFormatter.LoggerFormatter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFormatter.SimpleLoggerFormatter
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Utility.AppInfo;
using Framework.Legacy.Utility.LoggerEvent;
using Framework.Legacy.Utility.TimeFormatter;

namespace Framework.Legacy.Utility.LoggerFormatter
{
    public interface ILoggerFormatter
    {
        string Format(ILoggerEvent loggerEvent, IAppInfo appInfo);
    }

    public abstract class LoggerFormatter : ILoggerFormatter
    {
        // PORTED_RVA: 0x891cca4
        protected LoggerFormatter()
        {
        }

        public abstract string Format(ILoggerEvent loggerEvent, IAppInfo appInfo);
    }

    public class SimpleLoggerFormatter : LoggerFormatter
    {
        private readonly IDictionary<string, string> _args = new Dictionary<string, string>
        {
            { "{time}", "{0}" },
            { "{app_name}", "{1}" },
            { "{process}", "{2}" },
            { "{version}", "{3}" },
            { "{environment}", "{4}" },
            { "{level}", "{5}" },
            { "{source}", "{6}" },
            { "{category}", "{7}" },
            { "{message}", "{8}" },
        };
        private readonly string _format;
        private readonly ITimeFormatter _timeFormatter;

        // PORTED_RVA: 0x891ccac
        public SimpleLoggerFormatter(string format, ITimeFormatter timeFormatter)
        {
            _format = Replace(format);
            _timeFormatter = timeFormatter;
        }

        // PORTED_RVA: 0x891d2d4
        public override string Format(ILoggerEvent loggerEvent, IAppInfo appInfo)
        {
            string message = loggerEvent.BuildMessage();
            return string.Format(
                _format,
                _timeFormatter,
                appInfo.Name,
                appInfo.Process,
                appInfo.Version,
                appInfo.Environment,
                loggerEvent.Level.Name,
                loggerEvent.Source,
                loggerEvent.Category,
                message);
        }

        // PORTED_RVA: 0x891cfbc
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
