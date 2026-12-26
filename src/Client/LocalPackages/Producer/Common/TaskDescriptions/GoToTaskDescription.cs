// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GoToTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Quest)]
    [NodeCategory("Квесты")]
    [NodeDisplay("Go To", "Возврат к задаче квеста: гасит всё, что идёт после неё, сбрасывает эти задачи в журнале и начинает задачу заново", 0.86f, 0.42f, 0.22f, true, false, 2)]
    [NodeHint("↩ {task|выбери задачу}")]
    [NodeSearchAliases("goto", "go to", "retry", "back", "jump", "rewind", "возврат", "назад", "повтор", "откат", "переход")]
    [ProducerType(typeof(IProducerTaskDescription), "goto")]
    public sealed class GoToTaskDescription : ProducerTaskDescription
    {
        public const string NodeType = "goto";
        public const string TaskKey = "task";
        public const string OutPort = "out";

        // PORTED_RVA: 0x44e55c8
        public static readonly FlowPort OutFlowPort = new FlowPort("out");

        // PORTED_RVA: 0x44e518c
        [FieldLabel(null)]
        [FieldPlaceholder("выбери задачу")]
        [GraphObjective]
        public string Task { get; }

        // PORTED_RVA: 0x44e5194
        // PORTED_RVA: 0x44e519c
        [FieldExclude]
        public string TargetNodeId { get; internal set; }

        // PORTED_RVA: 0x44e51a4
        public GoToTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Task = descrNode.GetString("task", string.Empty);
        }

        // PORTED_RVA: 0x44e5254
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Task))
            {
                context.ErrorAt("goto-task", "task", "У Go To не выбрана задача, к которой вернуться");
                return;
            }

            if (TargetNodeId == null)
            {
                context.ErrorAt("goto-task", "task", "Задачи '" + Task + "' нет в графе");
            }
        }

        // PORTED_RVA: 0x44e5448
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            IReadOnlyList<ProducerFlowPortSpec> specs = base.GetFlowOutputSpecs();
            if (TargetNodeId == null)
            {
                return specs;
            }

            List<ProducerFlowPortSpec> list = new List<ProducerFlowPortSpec>(specs);
            list.Add(new ProducerFlowPortSpec("out", "Go To", true));
            return list;
        }
    }
}
