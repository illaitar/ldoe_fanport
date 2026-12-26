// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerValueTask`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    public abstract class ProducerValueTask<TDescription> : ProducerTask<TDescription>, IProducerValueNode where TDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x774299c
        public sealed override bool IsInstant => true;

        // PORTED_RVA: 0x77429a4
        public sealed override bool NeedsTick => false;

        // PORTED_RVA: 0x77429ac
        public ProducerTaskDescription ValueDescription => Description;

        // PORTED_RVA: 0x7742998
        protected ProducerValueTask(TDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x77429c8
        public sealed override bool TryStart() => false;

        // PORTED_RVA: 0x77429d0
        protected sealed override void OnStart()
        {
        }

        public abstract bool TryEvaluateValue(FlowPort port, out object value);
    }
}
