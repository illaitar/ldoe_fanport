// PORTED_CLASS: LocalPackages.Producer.Tasks.AmountTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class AmountTask : ProducerNumericValueTask<AmountTaskDescription>
    {
        // PORTED_RVA: 0x4628aa4
        private static readonly Func<object, IAmount> BuildAmount = AmountTaskDescription.BuildAmount;
        private BoundDataInstanceCache<IAmount> _amountCache;

        // PORTED_RVA: 0x462876c
        public AmountTask(AmountTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x46287cc
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            IAmount amount = GetBoundDataInstance(
                "amount",
                Description.amountRaw,
                ref _amountCache,
                BuildAmount,
                Description.Amount);
            if (amount == null)
            {
                return false;
            }

            float generated = (float)amount.Generate(Context.Entity, Context.Arguments);
            value = new NumericValue(generated);
            return true;
        }
    }
}
