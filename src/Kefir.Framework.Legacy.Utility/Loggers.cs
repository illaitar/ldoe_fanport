// PORTED_CLASS: Framework.Legacy.Utility.Loggers.ILoggers
// PORTED_CLASS: Framework.Legacy.Utility.Loggers.Loggers
using System.Collections.Generic;
using Framework.Legacy.Utility.Logger;
using Framework.Legacy.Utility.Logger.Custom;
using Framework.Legacy.Utility.LoggerContext;

namespace Framework.Legacy.Utility.Loggers
{
    public interface ILoggers
    {
        ILogger Get(string category);
        ILogger ToggleableGet(string category);
    }

    public class Loggers : ILoggers
    {
        private readonly ILoggerContext _context;
        private readonly string _source;
        private readonly IDictionary<string, ILogger> _loggers = new Dictionary<string, ILogger>();

        // PORTED_RVA: 0x891bb4c
        public Loggers(ILoggerContext context, string source)
        {
            _context = context;
            _source = source;
        }

        // PORTED_RVA: 0x891bc04
        public ILogger Get(string category)
        {
            if (!_loggers.TryGetValue(category, out ILogger logger))
            {
                logger = new Logger.Logger(_context, _source, category);
                _loggers.Add(category, logger);
            }
            return logger;
        }

        // PORTED_RVA: 0x891bdd8
        public ILogger ToggleableGet(string category)
        {
            if (!_loggers.TryGetValue(category, out ILogger logger))
            {
                logger = new ToggleableLogger(_context, _source, category);
                _loggers.Add(category, logger);
            }
            return logger;
        }
    }
}
