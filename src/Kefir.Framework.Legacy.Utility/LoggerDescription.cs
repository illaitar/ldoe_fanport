// PORTED_CLASS: Framework.Legacy.Utility.LoggerDescription.ILoggerDescription
// PORTED_CLASS: Framework.Legacy.Utility.LoggerDescription.LoggerDescription
using Framework.Legacy.Utility.LoggerLevel;
using Framework.Legacy.Utility.LoggerNode;

namespace Framework.Legacy.Utility.LoggerDescription
{
    public interface ILoggerDescription
    {
        ILoggerLevel MinLevel { get; }
        ILoggerNode Node { get; }
    }

    public class LoggerDescription : ILoggerDescription
    {
        private readonly ILoggerLevel _minLevel;
        private readonly ILoggerNode _node;

        public ILoggerLevel MinLevel
        {
            // PORTED_RVA: 0x891e984
            get => _minLevel;
        }

        public ILoggerNode Node
        {
            // PORTED_RVA: 0x891e98c
            get => _node;
        }

        // PORTED_RVA: 0x891e940
        public LoggerDescription(ILoggerLevel minLevel, ILoggerNode node)
        {
            _minLevel = minLevel;
            _node = node;
        }
    }
}
