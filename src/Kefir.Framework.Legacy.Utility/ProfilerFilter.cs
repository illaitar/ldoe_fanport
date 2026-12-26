// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.IProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.ProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.CompositeProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.AndProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.OrProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.NotProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.CategoryProfilerFilter
// PORTED_CLASS: Framework.Legacy.Utility.ProfilerFilter.SourceProfilerFilter
using System.Collections.Generic;

namespace Framework.Legacy.Utility.ProfilerFilter
{
    public interface IProfilerFilter
    {
    }

    public abstract class ProfilerFilter : IProfilerFilter
    {
        // PORTED_RVA: 0x891b9dc
        protected ProfilerFilter()
        {
        }
    }

    public abstract class CompositeProfilerFilter : ProfilerFilter
    {
        protected readonly IEnumerable<IProfilerFilter> _filters;

        // PORTED_RVA: 0x891b91c
        protected CompositeProfilerFilter(IEnumerable<IProfilerFilter> filters)
        {
            _filters = filters;
        }
    }

    public class AndProfilerFilter : CompositeProfilerFilter
    {
        // PORTED_RVA: 0x891b8ec
        public AndProfilerFilter(IEnumerable<IProfilerFilter> filters)
            : base(filters)
        {
        }
    }

    public class OrProfilerFilter : CompositeProfilerFilter
    {
        // PORTED_RVA: 0x891ba14
        public OrProfilerFilter(IEnumerable<IProfilerFilter> filters)
            : base(filters)
        {
        }
    }

    public class NotProfilerFilter : ProfilerFilter
    {
        private readonly IProfilerFilter _filter;

        // PORTED_RVA: 0x891b9e4
        public NotProfilerFilter(IProfilerFilter filter)
        {
            _filter = filter;
        }
    }

    public class CategoryProfilerFilter : ProfilerFilter
    {
        private readonly ICollection<string> _categories;

        // PORTED_RVA: 0x891b94c
        public CategoryProfilerFilter(IEnumerable<string> categories)
        {
            _categories = new HashSet<string>(categories);
        }
    }

    public class SourceProfilerFilter : ProfilerFilter
    {
        private readonly ICollection<string> _sources;

        // PORTED_RVA: 0x891ba44
        public SourceProfilerFilter(IEnumerable<string> sources)
        {
            _sources = new HashSet<string>(sources);
        }
    }
}
