// PORTED_CLASS: LocalPackages.Producer.Tasks.SelectorTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class SelectorTask : ProducerTask<SelectorTaskDescription>
    {
        private int _selected;

        // PORTED_RVA: 0x48d86e4
        public override bool IsInstant => true;

        // PORTED_RVA: 0x48d867c
        public SelectorTask(SelectorTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _selected = -1;
        }

        // PORTED_RVA: 0x48d86ec
        public override string GetRuntimeDisplayValue()
        {
            if (_selected < 0)
            {
                return null;
            }

            return "Выбран '" + GetPort(_selected).Name + "'";
        }

        // PORTED_RVA: 0x48d8940
        protected override void OnReset()
        {
            _selected = -1;
        }

        // PORTED_RVA: 0x48d894c
        protected override void OnStart()
        {
            _selected = FindWinner();
            Complete(GetPort(_selected));
        }

        // PORTED_RVA: 0x48d897c
        private int FindWinner()
        {
            IReadOnlyList<SelectorCase> cases = Description.cases;
            for (int i = 0; i < cases.Count; i++)
            {
                SelectorCase c = cases[i];
                if (Context.TryGetRawValue(c.Key, out object current) && c.Matches(current))
                {
                    return i;
                }
            }

            return cases.Count;
        }

        // PORTED_RVA: 0x48d87b4
        private FlowPort GetPort(int index)
        {
            IReadOnlyList<SelectorCase> cases = Description.cases;
            if (index >= 0 && index < cases.Count)
            {
                return cases[index].FlowPort;
            }

            return SelectorTaskDescription.DefaultFlowPort;
        }
    }
}
