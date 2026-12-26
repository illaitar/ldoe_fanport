// PORTED_CLASS: LocalPackages.Producer.Tasks.FinishTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class FinishTask : ProducerTask<FinishTaskDescription>
    {
        // PORTED_RVA: 0x47965a0
        public override bool IsInstant => true;

        // PORTED_RVA: 0x47965a8
        internal override bool IsGraphSink => true;

        // PORTED_RVA: 0x4796540
        public FinishTask(FinishTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47965b0
        protected override void OnStart()
        {
            string mode = Description.Outcome;
            if (mode == "end")
            {
                EndBranch();
            }
            else if (mode == "completed")
            {
                Finish(ProducerOutcome.Completed);
            }
            else if (mode == "stopped")
            {
                Finish(ProducerOutcome.Stopped);
            }
            else
            {
                Fail();
            }
        }

        // PORTED_RVA: 0x47966bc
        private void Finish(ProducerOutcome outcome)
        {
            object result = Description.Result.Read(Values);
            if (RuntimeProducer != null)
            {
                if (RuntimeProducer.TryFinishRun(this, outcome, result))
                {
                    EndBranch();
                    return;
                }

                RuntimeProducer.RequestFinish(outcome, result);
            }

            DrainIfStillRunning();
        }

        // PORTED_RVA: 0x47967c8
        private void DrainIfStillRunning()
        {
            if (TaskState == ProducerTaskState.Running)
            {
                Complete();
            }
        }
    }
}
