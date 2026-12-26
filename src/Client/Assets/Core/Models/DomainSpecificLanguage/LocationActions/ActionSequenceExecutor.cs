// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ActionSequenceExecutor
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ActionSequenceExecutor
    {
        private readonly IEnumerator<Func<bool>> _actionEnumerator;

        // PORTED_RVA: 0x4517414
        public ActionSequenceExecutor(IEnumerable<Func<bool>> sequence)
        {
            _actionEnumerator = sequence.GetEnumerator();
            _actionEnumerator.MoveNext();
        }

        // PORTED_RVA: 0x45174e8
        public void Execute()
        {
            if (_actionEnumerator.Current != null && _actionEnumerator.Current())
            {
                _actionEnumerator.MoveNext();
            }
        }
    }
}
