// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CountOfPeriodsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CountOfPeriodsAmount : Amount
    {
        private readonly IAmount _startTs;
        private readonly IAmount _period;
        private readonly IAmount _numberOfCycles;
        private readonly IAmount _timeSpanOfLeftBorder;
        private readonly bool _takeAccountOfEventLength;

        // PORTED_RVA: 0x47cd0fc
        public CountOfPeriodsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _startTs = BuildTyped<IAmount>(descrNode.GetValue("start_ts", (object)0));
            _period = BuildTyped<IAmount>(descrNode.GetValue("period", (object)0));
            _numberOfCycles = BuildTyped<IAmount>(descrNode.GetValue("number_of_cycles", (object)0));
            _timeSpanOfLeftBorder = BuildTyped<IAmount>(descrNode.GetValue("time_span_of_left_border", (object)0));
            _takeAccountOfEventLength = descrNode.GetBool("take_account_of_event_length", false);
        }

        // PORTED_RVA: 0x47cd44c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            double now = entity.Context.TsNow.Now;
            double startTs = _startTs.Generate(entity, arguments);
            double numberOfCycles = _numberOfCycles.Generate(entity, arguments);
            double period = _period.Generate(entity, arguments);
            double leftBorder = _timeSpanOfLeftBorder.Generate(entity, arguments);
            int count = (int)((now - startTs) / period);
            if (_takeAccountOfEventLength && now > startTs + leftBorder + period * count)
            {
                count++;
            }
            return count % numberOfCycles;
        }
    }
}
