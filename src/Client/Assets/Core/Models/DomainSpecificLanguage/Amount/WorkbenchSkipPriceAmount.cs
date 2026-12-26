// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.WorkbenchSkipPriceAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class WorkbenchSkipPriceAmount : Amount
    {
        private readonly string _secondsArgument;
        private readonly int _period;

        // PORTED_RVA: 0x47ec780
        public WorkbenchSkipPriceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _secondsArgument = descrNode.GetString("seconds_argument", string.Empty);
            _period = descrNode.GetInt("period", 0);
        }

        // PORTED_RVA: 0x47ec848
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return Math.Floor(SecondsAmount(entity, arguments) / _period);
        }

        // PORTED_RVA: 0x47ec8ec
        private double SecondsAmount(IEntity entity, IArguments arguments)
        {
            return arguments.GetDouble(_secondsArgument, 0.0);
        }
    }
}
