// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarStatTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class AvatarStatTask : ProducerNumericValueTask<AvatarStatTaskDescription>
    {
        private const string NodeTypeName = "AvatarStat";

        // PORTED_RVA: 0x479102c
        public AvatarStatTask(AvatarStatTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x479108c
        public override bool TryEvaluateNumericValue(FlowPort port, out NumericValue value)
        {
            value = default;
            if (!port.Equals(FlowPort.Result))
            {
                return false;
            }

            if (string.IsNullOrEmpty(Description.Stat))
            {
                return false;
            }

            string trackingKey = Description.TrackingKey.Read(Values);
            if (string.IsNullOrEmpty(trackingKey))
            {
                return false;
            }

            CharacterModel character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, NodeTypeName);
            float result;
            if (character == null)
            {
                result = 0f;
            }
            else
            {
                if (!character.Stats.TryGetValue(Description.Stat, out IResource stat))
                {
                    return false;
                }

                result = Description.Measure == AvatarStatMeasure.Share
                    ? ProducerAvatars.Share(stat)
                    : (float)stat.GetAmount();
            }

            value = new NumericValue(result);
            return true;
        }
    }
}
