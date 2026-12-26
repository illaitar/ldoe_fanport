// PORTED_CLASS: LocalPackages.Producer.Tasks.SetBlackboardTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class SetBlackboardTask : ProducerTask<SetBlackboardTaskDescription>
    {
        // PORTED_RVA: 0x48d8c48
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48d8be8
        public SetBlackboardTask(SetBlackboardTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x48d8c50
        protected override void OnStart()
        {
            if (!string.IsNullOrEmpty(Description.key))
            {
                object value = Description.value.Read(Values);
                if (Description.operation == SetBlackboardOperation.Set)
                {
                    Context.Set(Description.key, value);
                }
                else
                {
                    Adjust(value);
                }
            }

            Complete();
        }

        // PORTED_RVA: 0x48d8dc8
        private void Adjust(object value)
        {
            string key = Description.key;
            if (!SetBlackboardTaskDescription.TryGetStep(value, out float step))
            {
                return;
            }

            if (Description.operation == SetBlackboardOperation.Decrement)
            {
                step = -step;
            }

            object raw = Context.GetRawValue(key);
            if (raw is int intValue)
            {
                Context.Set(key, intValue + (int)step);
                return;
            }

            if (raw is float floatValue)
            {
                Context.Set(key, floatValue + step);
                return;
            }

            if (raw != null)
            {
                return;
            }

            float rounded = Mathf.Round(step);
            if (Mathf.Approximately(rounded, step))
            {
                Context.Set(key, (int)step);
            }
            else
            {
                Context.Set(key, step);
            }
        }
    }
}
