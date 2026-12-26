// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerTask`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    public abstract class ProducerTask<TDescription> : ProducerTask where TDescription : IProducerTaskDescription
    {
        // PORTED_RVA: 0x77426f0
        public new TDescription Description => (TDescription)base.Description;

        // PORTED_RVA: 0x7742758
        protected ProducerTask(TDescription description, IProducerContext context) : base(description, context)
        {
        }
    }
}
