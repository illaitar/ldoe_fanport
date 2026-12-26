// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ProducerEventTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public abstract class ProducerEventTaskDescription : ProducerTaskDescription
    {
        public const string CategoryName = "События";

        // PORTED_RVA: 0x46158a8
        protected ProducerEventTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }
    }
}
