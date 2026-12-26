// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.ILoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.LoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.CompositeLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.AndLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.OrLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.NotLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.CategoryLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.SourceLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.LevelMatchLoggerFilter
// PORTED_CLASS: Framework.Legacy.Utility.LoggerFilter.LevelRangeLoggerFilter
using System.Collections.Generic;
using Framework.Legacy.Utility.LoggerEvent;
using Framework.Legacy.Utility.LoggerLevel;

namespace Framework.Legacy.Utility.LoggerFilter
{
    public interface ILoggerFilter
    {
        bool Check(ILoggerEvent loggerEvent);
    }

    public abstract class LoggerFilter : ILoggerFilter
    {
        // PORTED_RVA: 0x891dd24
        protected LoggerFilter()
        {
        }

        public abstract bool Check(ILoggerEvent loggerEvent);
    }

    public abstract class CompositeLoggerFilter : LoggerFilter
    {
        protected readonly IEnumerable<ILoggerFilter> _filters;

        // PORTED_RVA: 0x891d934
        protected CompositeLoggerFilter(IEnumerable<ILoggerFilter> filters)
        {
            _filters = filters;
        }
    }

    public class AndLoggerFilter : CompositeLoggerFilter
    {
        // PORTED_RVA: 0x891d904
        public AndLoggerFilter(IEnumerable<ILoggerFilter> filters)
            : base(filters)
        {
        }

        // PORTED_RVA: 0x891d964
        public override bool Check(ILoggerEvent loggerEvent)
        {
            foreach (ILoggerFilter filter in _filters)
            {
                if (!filter.Check(loggerEvent))
                {
                    return false;
                }
            }
            return true;
        }
    }

    public class OrLoggerFilter : CompositeLoggerFilter
    {
        // PORTED_RVA: 0x891e328
        public OrLoggerFilter(IEnumerable<ILoggerFilter> filters)
            : base(filters)
        {
        }

        // PORTED_RVA: 0x891e358
        public override bool Check(ILoggerEvent loggerEvent)
        {
            foreach (ILoggerFilter filter in _filters)
            {
                if (filter.Check(loggerEvent))
                {
                    return true;
                }
            }
            return false;
        }
    }

    public class NotLoggerFilter : LoggerFilter
    {
        private readonly ILoggerFilter _filter;

        // PORTED_RVA: 0x891e244
        public NotLoggerFilter(ILoggerFilter filter)
        {
            _filter = filter;
        }

        // PORTED_RVA: 0x891e274
        public override bool Check(ILoggerEvent loggerEvent)
        {
            return !_filter.Check(loggerEvent);
        }
    }

    public class CategoryLoggerFilter : LoggerFilter
    {
        private readonly ICollection<string> _categories;

        // PORTED_RVA: 0x891dc94
        public CategoryLoggerFilter(IEnumerable<string> categories)
        {
            _categories = new HashSet<string>(categories);
        }

        // PORTED_RVA: 0x891dd2c
        public override bool Check(ILoggerEvent loggerEvent)
        {
            return _categories.Contains(loggerEvent.Category);
        }
    }

    public class SourceLoggerFilter : LoggerFilter
    {
        private readonly ICollection<string> _sources;

        // PORTED_RVA: 0x891e690
        public SourceLoggerFilter(IEnumerable<string> sources)
        {
            _sources = new HashSet<string>(sources);
        }

        // PORTED_RVA: 0x891e720
        public override bool Check(ILoggerEvent loggerEvent)
        {
            return _sources.Contains(loggerEvent.Source);
        }
    }

    public class LevelMatchLoggerFilter : LoggerFilter
    {
        private readonly ILoggerLevel _level;

        // PORTED_RVA: 0x891de50
        public LevelMatchLoggerFilter(ILoggerLevel level)
        {
            _level = level;
        }

        // PORTED_RVA: 0x891de80
        public override bool Check(ILoggerEvent loggerEvent)
        {
            return loggerEvent.Level.Value == _level.Value;
        }
    }

    public class LevelRangeLoggerFilter : LoggerFilter
    {
        private readonly ILoggerLevel _min;
        private readonly ILoggerLevel _max;

        // PORTED_RVA: 0x891e004
        public LevelRangeLoggerFilter(ILoggerLevel min, ILoggerLevel max)
        {
            _min = min;
            _max = max;
        }

        // PORTED_RVA: 0x891e048
        public override bool Check(ILoggerEvent loggerEvent)
        {
            int value = loggerEvent.Level.Value;
            return value >= _min.Value && value <= _max.Value;
        }
    }
}
