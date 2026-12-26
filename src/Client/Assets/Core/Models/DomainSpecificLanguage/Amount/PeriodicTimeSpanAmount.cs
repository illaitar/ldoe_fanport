// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PeriodicTimeSpanAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PeriodicTimeSpanAmount : Amount
    {
        private readonly IAmount _startTs;
        private readonly IAmount _period;
        private readonly IAmount _timeSpan;
        private readonly IAmount _endTs;

        // PORTED_RVA: 0x47dcae8
        public PeriodicTimeSpanAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _startTs = BuildTyped<IAmount>(descrNode.GetValue("start_ts", (object)0));
            _period = BuildTyped<IAmount>(descrNode.GetValue("period", (object)0));
            _timeSpan = BuildTyped<IAmount>(descrNode.GetValue("time_span", (object)0));
            _endTs = BuildTyped<IAmount>(descrNode.GetValue("end_ts", (object)0));
        }

        // PORTED_RVA: 0x47dce0c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double now = entity.Context.TsNow.Now;
            double startTs = _startTs.Generate(entity, arguments);
            double endTs = _endTs.Generate(entity, arguments);
            if (now < startTs || now > endTs)
            {
                return 0.0;
            }

            double timeSpan = _timeSpan.Generate(entity, arguments);
            double period = _period.Generate(entity, arguments);
            double elapsed = Math.Max(now - (startTs + period * (int)((now - startTs) / period)), 0.0);
            return elapsed <= timeSpan ? elapsed : 0.0;
        }
    }
}
