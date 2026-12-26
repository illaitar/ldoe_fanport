// PORTED_CLASS: Framework.Legacy.Utility.LoggerEvent.ILoggerEvent
// PORTED_CLASS: Framework.Legacy.Utility.LoggerEvent.LoggerEvent
// PORTED_CLASS: Framework.Legacy.Utility.LoggerEvent.MessageLoggerEvent
// PORTED_CLASS: Framework.Legacy.Utility.LoggerEvent.FormatableLoggerEvent
using Framework.Legacy.Utility.LoggerLevel;

namespace Framework.Legacy.Utility.LoggerEvent
{
    public interface ILoggerEvent
    {
        ILoggerLevel Level { get; }
        string Source { get; }
        string Category { get; }
        string BuildMessage();
    }

    public abstract class LoggerEvent : ILoggerEvent
    {
        private readonly ILoggerLevel _level;
        private readonly string _source;
        private readonly string _category;

        public ILoggerLevel Level
        {
            // PORTED_RVA: 0x891e8f4
            get => _level;
        }

        public string Source
        {
            // PORTED_RVA: 0x891e8fc
            get => _source;
        }

        public string Category
        {
            // PORTED_RVA: 0x891e904
            get => _category;
        }

        // PORTED_RVA: 0x891e884
        protected LoggerEvent(ILoggerLevel level, string source, string category)
        {
            _level = level;
            _source = source;
            _category = category;
        }

        public abstract string BuildMessage();
    }

    public class MessageLoggerEvent : LoggerEvent
    {
        private readonly string _message;

        // PORTED_RVA: 0x891e90c
        public MessageLoggerEvent(ILoggerLevel level, string source, string category, string message)
            : base(level, source, category)
        {
            _message = message;
        }

        // PORTED_RVA: 0x891e938
        public override string BuildMessage()
        {
            return _message;
        }
    }

    public class FormatableLoggerEvent : LoggerEvent
    {
        private readonly string _format;
        private readonly object[] _args;

        // PORTED_RVA: 0x891e844
        public FormatableLoggerEvent(ILoggerLevel level, string source, string category, string format, object[] args)
            : base(level, source, category)
        {
            _format = format;
            _args = args;
        }

        // PORTED_RVA: 0x891e8e4
        public override string BuildMessage()
        {
            return string.Format(_format, _args);
        }
    }
}
