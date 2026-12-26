// PORTED_CLASS: Assets.Core.Models.Companions.CompanionStatTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionStatTask : ProducerNumericValueTask<CompanionStatTaskDescription>
    {
        // PORTED_RVA: 0x4503f08
        public CompanionStatTask(CompanionStatTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4503f68
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            CompanionService companions = Context?.EntityContext?.Player?.Companions;
            if (companions == null)
            {
                return false;
            }

            string companionId = Context.Get<string>(CompanionBlackboard.CompanionIdKey);
            if (!companions.TryResolveId(companionId, Context.Entity, out string resolvedId))
            {
                return false;
            }

            if (!companions.TryGetDescription(resolvedId, out CompanionDescription description) ||
                !description.HasStat(Description.Stat))
            {
                return false;
            }

            value = new NumericValue((float)companions.GetLevelStat(resolvedId, Description.Stat));
            return true;
        }
    }
}
