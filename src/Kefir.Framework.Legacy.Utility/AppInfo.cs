// PORTED_CLASS: Framework.Legacy.Utility.AppInfo.IAppInfo
// PORTED_CLASS: Framework.Legacy.Utility.AppInfo.AppInfo
namespace Framework.Legacy.Utility.AppInfo
{
    public interface IAppInfo
    {
        string Name { get; }
        int Process { get; }
        string Version { get; }
        string Environment { get; }
    }

    public class AppInfo : IAppInfo
    {
        private readonly string _name;
        private readonly int _process;
        private readonly string _version;
        private readonly string _environment;

        public string Name
        {
            // PORTED_RVA: 0x891fc5c
            get => _name;
        }

        public int Process
        {
            // PORTED_RVA: 0x891fc64
            get => _process;
        }

        public string Version
        {
            // PORTED_RVA: 0x891fc6c
            get => _version;
        }

        public string Environment
        {
            // PORTED_RVA: 0x891fc74
            get => _environment;
        }

        // PORTED_RVA: 0x891fbf4
        public AppInfo(string name, int process, string version, string environment)
        {
            _name = name;
            _process = process;
            _version = version;
            _environment = environment;
        }
    }
}
