// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PeriodicTimeBorderAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PeriodicTimeBorderAmount : Amount
    {
        private readonly IAmount _startTs;
        private readonly IAmount _period;
        private readonly IAmount _timeSpanOfLeftBorder;

        // PORTED_RVA: 0x47dc580
        public PeriodicTimeBorderAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _startTs = BuildTyped<IAmount>(descrNode.GetValue("start_ts", (object)0));
            _period = BuildTyped<IAmount>(descrNode.GetValue("period", (object)0));
            _timeSpanOfLeftBorder = BuildTyped<IAmount>(descrNode.GetValue("time_span_of_left_border", (object)0));
        }

        // PORTED_RVA: 0x47dc804
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double now = entity.Context.TsNow.Now;
            double startTs = _startTs.Generate(entity, arguments);
            if (now < startTs)
            {
                return startTs;
            }

            double leftBorder = _timeSpanOfLeftBorder.Generate(entity, arguments);
            double period = _period.Generate(entity, arguments);
            double currentStart = startTs + period * (int)((now - startTs) / period);
            return now - currentStart >= leftBorder ? currentStart + period : currentStart;
        }
    }
}
