// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ObjectReference
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public static class ObjectReference
    {
        public const string ObjectKey = "object";

        // PORTED_RVA: 0x44e71a8
        public static bool TryResolve(IProducerNodeValidationContext context, ProducerTaskDescription node, out ObjectTaskDescription target)
        {
            target = null;
            ProducerInputBinding binding = node.GetInputBinding("object");
            if (binding == null)
            {
                context.ErrorAt("object-reference", "object", "Протяни в Object выход Object у ноды Object или переменную блекборда, в которую она пишет id");
                return false;
            }

            if (binding.Source == ProducerInputSource.NodeOutput)
            {
                if (context.TryGetNode(binding.SourceNodeId, out IProducerTaskDescription sourceNode) && sourceNode is ObjectTaskDescription objectNode)
                {
                    target = objectNode;
                    return true;
                }

                context.ErrorAt("object-reference", "object", "Провод в Object идёт от '" + binding.SourceNodeId + "', а не от ноды Object");
                return false;
            }

            foreach (IProducerTaskDescription task in context.Producer.Tasks)
            {
                if (task is ObjectTaskDescription objectTask && objectTask.BlackboardKey == binding.BlackboardKey)
                {
                    if (target != null)
                    {
                        context.ErrorAt("object-reference", "object", "В переменную '" + binding.BlackboardKey + "' пишут несколько нод Object: непонятно, какой объект ждать");
                        target = null;
                        return false;
                    }

                    target = objectTask;
                }
            }

            if (target != null)
            {
                return true;
            }

            context.ErrorAt("object-reference", "object", "В переменную '" + binding.BlackboardKey + "' не пишет ни одна нода Object: выбери её в Blackboard Key у Object");
            return false;
        }
    }
}
