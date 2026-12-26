// PORTED_CLASS: LocalPackages.Producer.Tasks.SwitchTask`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public abstract class SwitchTask<TDescription, T> : ProducerTask<TDescription>
        where TDescription : SwitchTaskDescription<T>
    {
        // PORTED_RVA: 0x7b996d8
        public override bool IsInstant => true;

        // PORTED_RVA: 0x7b996c8
        protected SwitchTask(TDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x7b996e0
        protected override void OnStart()
        {
            T value = Description.value.Read(Values);
            IList<T> cases = Description.cases;
            for (int i = 0; i < cases.Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(value, cases[i]))
                {
                    Complete(Description.CaseFlowPort(i));
                    return;
                }
            }

            Complete(SwitchTaskDescription<T>.DefaultFlowPort);
        }
    }
}
