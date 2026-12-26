// PORTED_CLASS: Framework.Legacy.Utility.ProfilerDescription.IProfilerDescription
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerDescription.ProfilerDescription
using Framework.Legacy.Utility.ProfilerNode;

namespace Framework.Legacy.Utility.ProfilerDescription
{
    public interface IProfilerDescription
    {
    }

    public class ProfilerDescription : IProfilerDescription
    {
        private readonly bool _isEnabled;
        private readonly IProfilerNode _node;

        // PORTED_RVA: 0x891bad4
        public ProfilerDescription(bool isEnabled, IProfilerNode node)
        {
            _isEnabled = isEnabled;
            _node = node;
        }
    }
}
