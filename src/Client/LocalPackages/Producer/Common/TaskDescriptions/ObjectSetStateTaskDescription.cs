// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ObjectSetStateTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Объекты")]
    [NodeDisplay("Set Object State", "Переводит объект из ноды Object в другое состояние: вид, доступные действия и здоровье переключаются сами", 0.88f, 0.38f, 0.62f, true, true, 2)]
    [NodeHint("◆ → {state|состояние}")]
    [NodeSearchAliases("object state", "set state", "состояние", "объект", "object set state")]
    [ProducerType(typeof(IProducerTaskDescription), "object_set_state")]
    public sealed class ObjectSetStateTaskDescription : ProducerTaskDescription
    {
        public const string NodeType = "object_set_state";

        // PORTED_RVA: 0x44e7964
        [FieldLabel(null)]
        [FieldPlaceholder("провод от Object")]
        public ProducerInput<string> Object { get; }

        // PORTED_RVA: 0x44e7970
        [FieldLabel(null)]
        public string State { get; }

        // PORTED_RVA: 0x44e7978
        public ObjectSetStateTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Object = StringInput(descrNode, "object", string.Empty);
            State = descrNode.GetString("state", string.Empty);
        }

        // PORTED_RVA: 0x44e7a64
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!ObjectReference.TryResolve(context, this, out ObjectTaskDescription target))
            {
                return;
            }

            if (!target.States.Contains(State))
            {
                context.ErrorAt("object-unknown-state", "state", "У объекта '" + target.Id + "' нет состояния '" + State + "'");
            }
        }
    }
}
