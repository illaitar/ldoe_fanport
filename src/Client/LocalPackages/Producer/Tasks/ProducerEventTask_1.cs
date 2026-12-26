// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerEventTask`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public abstract class ProducerEventTask<TDescription> : ProducerTask<TDescription>
        where TDescription : ProducerEventTaskDescription
    {
        // PORTED_RVA: 0x7741a14
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x7741a10
        protected ProducerEventTask(TDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        protected abstract bool Subscribe();
        protected abstract void Unsubscribe();

        // PORTED_RVA: 0x7741a1c
        protected override void OnStart()
        {
            if (!Subscribe())
            {
                Fail();
            }
        }

        // PORTED_RVA: 0x7741a50
        protected override bool CanComplete() => false;

        // PORTED_RVA: 0x7741a58
        protected override void OnStop()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x7741a68
        protected override void OnComplete()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x7741a78
        protected override void OnReset()
        {
            Unsubscribe();
        }

        // PORTED_RVA: 0x7741a88
        protected void Fire()
        {
            Complete();
        }

        // PORTED_RVA: 0x7741aac
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? "Ждёт события" : null;
        }
    }
}
