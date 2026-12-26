// PORTED_CLASS: Framework.Legacy.Http.Selector.ISelector`1
// PORTED_CLASS: Framework.Legacy.Http.Selector.Selector`1
// PORTED_CLASS: Framework.Legacy.Http.Selector.FirstPredicateOrLastSelector`1
using System;
using System.Collections.Generic;

namespace Framework.Legacy.Http.Selector
{
    public interface ISelector<T>
    {
        T Select(IReadOnlyCollection<T> items);
    }

    public abstract class Selector<T> : ISelector<T>
    {
        // PORTED_RVA: 0x7a83b64
        protected Selector()
        {
        }

        public abstract T Select(IReadOnlyCollection<T> items);
    }

    public class FirstPredicateOrLastSelector<T> : Selector<T>
    {
        private readonly Func<T, bool> _predicate;

        // PORTED_RVA: 0x6b8c534
        public FirstPredicateOrLastSelector(Func<T, bool> predicate)
        {
            _predicate = predicate;
        }

        // PORTED_RVA: 0x6b8c56c
        public override T Select(IReadOnlyCollection<T> items)
        {
            T result = default;
            foreach (T item in items)
            {
                result = item;
                if (_predicate(item))
                {
                    return item;
                }
            }
            return result;
        }
    }
}
