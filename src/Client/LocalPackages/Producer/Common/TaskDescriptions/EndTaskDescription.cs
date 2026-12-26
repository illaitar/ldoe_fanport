// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.EndTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поток")]
    [NodeDisplay("End", "Заканчивает ветку; последняя завершает весь продюсер", 0.4f, 0.4f, 0.4f, true, false, 2)]
    [ProducerType(typeof(IProducerTaskDescription), "end")]
    public class EndTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e3370
        public EndTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
