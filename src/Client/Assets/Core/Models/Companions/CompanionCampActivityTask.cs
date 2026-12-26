// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampActivityTask
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampActivityTask : ProducerNumericValueTask<CompanionCampActivityTaskDescription>
    {
        // PORTED_RVA: 0x44fb220
        public CompanionCampActivityTask(CompanionCampActivityTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x44fb280
        public override bool HasNumericOutput(FlowPort port)
        {
            return port.Equals(CompanionCampActivityTaskDescription.DurationPort)
                || port.Equals(CompanionCampActivityTaskDescription.AnimationIndexPort)
                || port.Equals(CompanionCampActivityTaskDescription.SpotRadiusPort);
        }

        // PORTED_RVA: 0x44fb3b0
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            CompanionCampActivityDescription current = Current();
            if (port.Equals(CompanionCampActivityTaskDescription.AnimationIndexPort))
            {
                value = new NumericValue(current?.AnimationIndex ?? 0);
                return true;
            }
            if (port.Equals(CompanionCampActivityTaskDescription.DurationPort))
            {
                value = new NumericValue(current != null ? current.RollDuration() : 0f);
                return true;
            }
            if (port.Equals(CompanionCampActivityTaskDescription.SpotRadiusPort))
            {
                value = new NumericValue(current?.SpotRadius ?? 0f);
                return true;
            }
            value = default;
            return false;
        }

        // PORTED_RVA: 0x44fb6c8
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            if (HasNumericOutput(port))
            {
                value = null;
                if (TryEvaluateNumericValue(port, out NumericValue numericValue))
                {
                    value = BoxNumericValue(port, numericValue);
                    return true;
                }
                return false;
            }

            CompanionCampActivityDescription current = Current();
            if (port.Equals(CompanionCampActivityTaskDescription.AnimationPort))
            {
                value = current?.Animation ?? string.Empty;
                return true;
            }
            if (port.Equals(CompanionCampActivityTaskDescription.HasPhrasePort))
            {
                value = current != null && current.Phrases.Count > 0;
                return true;
            }
            if (port.Equals(CompanionCampActivityTaskDescription.PhrasePort))
            {
                value = current?.RollPhrase() ?? string.Empty;
                return true;
            }
            if (port.Equals(CompanionCampActivityTaskDescription.SeatedPort))
            {
                value = current != null && current.Seated;
                return true;
            }

            value = null;
            return false;
        }

        // PORTED_RVA: 0x44fb578
        private CompanionCampActivityDescription Current()
        {
            CompanionCampPickTask pick = CompanionCampPickTask.Find(RuntimeProducer);
            if (pick == null)
            {
                return null;
            }
            string activityId = Context.Get(CompanionBlackboard.CampActivityKey, string.Empty);
            return pick.Description.TryGetActivity(activityId, out CompanionCampActivityDescription activity) ? activity : null;
        }
    }
}
