// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ObjectWaitTaskDescription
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
    [NodeDisplay("Wait For Object", "Ждёт, пока игрок выполнит действие на объекте из ноды Object или объект перейдёт в состояние. Если объект уже в этом состоянии, завершается сразу", 0.88f, 0.38f, 0.62f, true, true, 2)]
    [NodeHint("◆ ждёт {action|}{state|}")]
    [NodeSearchAliases("object wait", "wait use", "wait state", "ждать", "использование", "объект", "разрушен")]
    [ProducerType(typeof(IProducerTaskDescription), "object_wait")]
    public sealed class ObjectWaitTaskDescription : ProducerTaskDescription
    {
        public const string NodeType = "object_wait";

        // PORTED_RVA: 0x44ea388
        [FieldLabel(null)]
        [FieldPlaceholder("провод от Object")]
        public ProducerInput<string> Object { get; }

        // PORTED_RVA: 0x44ea394
        [FieldLabel(null)]
        [FieldPlaceholder("действие")]
        public string Action { get; }

        // PORTED_RVA: 0x44ea39c
        [FieldLabel(null)]
        [FieldPlaceholder("или состояние")]
        public string State { get; }

        // PORTED_RVA: 0x44ea3a4
        [FieldExclude]
        public bool WaitsForState => string.IsNullOrEmpty(Action);

        // PORTED_RVA: 0x44ea3b0
        public ObjectWaitTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Object = StringInput(descrNode, "object", string.Empty);
            Action = descrNode.GetString("action", string.Empty);
            State = descrNode.GetString("state", string.Empty);
        }

        // PORTED_RVA: 0x44ea4dc
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!ObjectReference.TryResolve(context, this, out ObjectTaskDescription target))
            {
                return;
            }

            bool hasAction = !string.IsNullOrEmpty(Action);
            bool hasState = !string.IsNullOrEmpty(State);
            if (hasAction == hasState)
            {
                context.ErrorAt("object-wait-target", "action", "Wait For Object ждёт что-то одно: заполни Action или State");
                return;
            }

            if (hasAction)
            {
                if (!target.TryGetAction(Action, out _))
                {
                    context.ErrorAt("object-unknown-action", "action", "У объекта '" + target.Id + "' нет действия '" + Action + "'");
                }

                return;
            }

            if (!target.States.Contains(State))
            {
                context.ErrorAt("object-unknown-state", "state", "У объекта '" + target.Id + "' нет состояния '" + State + "'");
            }
        }
    }
}
