// PORTED_CLASS: LocalPackages.Producer.Tasks.InlineRunTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class InlineRunTask : ProducerTask<InlineRunTaskDescription>
    {
        private ProducerBranchSet _branches;
        private bool _exited;

        // PORTED_RVA: 0x479a700
        public InlineRunTask(InlineRunTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x479a760
        public override string GetRuntimeDisplayValue()
        {
            if (_branches != null && _branches.IsOpen)
            {
                return "Идёт";
            }

            return null;
        }

        // PORTED_RVA: 0x479a7c0
        protected override void OnStart()
        {
            _exited = false;
            _branches = new ProducerBranchSet(RuntimeProducer, this, Description.BranchPorts);
            _branches.Open(LaunchScope, ObjectiveBinding);
        }

        // PORTED_RVA: 0x479a8b0
        protected override void OnUpdate()
        {
            if (_branches == null)
            {
                return;
            }

            IReadOnlyList<FlowPort> active = _branches.Collect();
            if (_branches.HasRun(ProducerBranchPorts.BodyFlowPort) && !Contains(active, ProducerBranchPorts.BodyFlowPort))
            {
                TryFinishRun(ProducerOutcome.Completed, null);
                return;
            }

            _branches.Tick();
        }

        // PORTED_RVA: 0x479a9a4
        private static bool Contains(IReadOnlyList<FlowPort> ports, FlowPort port)
        {
            for (int i = 0; i < ports.Count; i++)
            {
                if (ports[i].Equals(port))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x479ac98
        protected override bool CanComplete()
        {
            return false;
        }

        // PORTED_RVA: 0x479aca0
        internal override bool TryFinishRun(ProducerOutcome outcome, object result)
        {
            if (TaskState != ProducerTaskState.Running || _exited)
            {
                return true;
            }

            Outputs.Set(Description.Id, FlowPort.Result, result);
            Exit();
            Complete(outcome == ProducerOutcome.Stopped ? InlineRunTaskDescription.StoppedFlowPort : InlineRunTaskDescription.CompletedFlowPort);
            return true;
        }

        // PORTED_RVA: 0x479ae00
        private void Exit()
        {
            if (_exited)
            {
                return;
            }

            _exited = true;
            _branches?.Close();
        }

        // PORTED_RVA: 0x479ae28
        protected override void OnStop()
        {
            Exit();
        }

        // PORTED_RVA: 0x479ae50
        protected override void OnReset()
        {
            _branches = null;
        }
    }
}
