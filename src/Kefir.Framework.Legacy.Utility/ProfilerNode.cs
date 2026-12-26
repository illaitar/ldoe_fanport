// PORTED_CLASS: Framework.Legacy.Utility.ProfilerNode.IProfilerNode
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerNode.ProfilerNode
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerNode.CompositeProfilerNode
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerNode.EmptyProfilerNode
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerNode.FilterProfilerNode
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerNode.SinkProfilerNode
using System.Collections.Generic;
using Framework.Legacy.Utility.ProfilerFilter;
using Framework.Legacy.Utility.ProfilerFormatter;
using Framework.Legacy.Utility.Sink;

namespace Framework.Legacy.Utility.ProfilerNode
{
    public interface IProfilerNode
    {
    }

    public abstract class ProfilerNode : IProfilerNode
    {
        // PORTED_RVA: 0x891b224
        protected ProfilerNode()
        {
        }
    }

    public class CompositeProfilerNode : ProfilerNode
    {
        private readonly IEnumerable<IProfilerNode> _profilers;

        // PORTED_RVA: 0x891b1f4
        public CompositeProfilerNode(IEnumerable<IProfilerNode> profilers)
        {
            _profilers = profilers;
        }
    }

    public class EmptyProfilerNode : ProfilerNode
    {
        // PORTED_RVA: 0x891b22c
        public EmptyProfilerNode()
        {
        }
    }

    public class FilterProfilerNode : ProfilerNode
    {
        private readonly IProfilerFilter _filter;
        private readonly IProfilerNode _profiler;

        // PORTED_RVA: 0x891b234
        public FilterProfilerNode(IProfilerFilter filter, IProfilerNode profiler)
        {
            _filter = filter;
            _profiler = profiler;
        }
    }

    public class SinkProfilerNode : ProfilerNode
    {
        private readonly ISink _sink;
        private readonly IProfilerFormatter _formatter;

        // PORTED_RVA: 0x891b278
        public SinkProfilerNode(ISink sink, IProfilerFormatter formatter)
        {
            _sink = sink;
            _formatter = formatter;
        }
    }
}
