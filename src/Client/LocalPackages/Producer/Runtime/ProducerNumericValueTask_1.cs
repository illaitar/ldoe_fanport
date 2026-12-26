// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerNumericValueTask`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Runtime
{
    public abstract class ProducerNumericValueTask<TDescription> : ProducerValueTask<TDescription>, IProducerNumericValueNode, IProducerValueNode where TDescription : ProducerTaskDescription
    {
        private Dictionary<FlowPort, ProducerValueBox> _boxes;

        // PORTED_RVA: 0x7742538
        protected ProducerNumericValueTask(TDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x774253c
        public virtual bool HasNumericOutput(FlowPort port) => true;

        public abstract bool TryEvaluateNumericValue(FlowPort port, out NumericValue value);

        // PORTED_RVA: 0x7742544
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            value = null;
            if (!TryEvaluateNumericValue(port, out NumericValue numericValue))
                return false;

            value = BoxNumericValue(port, numericValue);
            return true;
        }

        // PORTED_RVA: 0x77425e4
        public object BoxNumericValue(FlowPort port, NumericValue value)
        {
            if (_boxes == null)
                _boxes = new Dictionary<FlowPort, ProducerValueBox>();

            _boxes.TryGetValue(port, out ProducerValueBox box);
            object boxed = value.Box(ref box);
            _boxes[port] = box;
            return boxed;
        }
    }
}
