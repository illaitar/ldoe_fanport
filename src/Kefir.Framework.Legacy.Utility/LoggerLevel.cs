// PORTED_CLASS: Framework.Legacy.Utility.LoggerLevel.ILoggerLevel
// PORTED_CLASS: Framework.Legacy.Utility.LoggerLevel.LoggerLevel
namespace Framework.Legacy.Utility.LoggerLevel
{
    public interface ILoggerLevel
    {
        int Value { get; }
        string Name { get; }
    }

    public class LoggerLevel : ILoggerLevel
    {
        public static readonly ILoggerLevel Debug;
        public static readonly ILoggerLevel Info;
        public static readonly ILoggerLevel Warning;
        public static readonly ILoggerLevel Error;
        public static readonly ILoggerLevel Fatal;
        public static readonly ILoggerLevel None;

        private readonly int _value;
        private readonly string _name;

        public int Value
        {
            // PORTED_RVA: 0x891ca50
            get => _value;
        }

        public string Name
        {
            // PORTED_RVA: 0x891ca58
            get => _name;
        }

        // PORTED_RVA: 0x891ca60
        static LoggerLevel()
        {
            Debug = new LoggerLevel(0, "debug");
            Info = new LoggerLevel(1, "info");
            Warning = new LoggerLevel(2, "warning");
            Error = new LoggerLevel(3, "error");
            Fatal = new LoggerLevel(4, "fatal");
            None = new LoggerLevel(5, null);
        }

        // PORTED_RVA: 0x891ca18
        private LoggerLevel(int value, string name)
        {
            _value = value;
            _name = name;
        }
    }
}
