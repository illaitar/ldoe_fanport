// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.InlineRunTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поток")]
    [NodeDisplay("Inline Run", "Запуск прямо в графе: Body и Watcher идут как свой прогон, CompleteProducer и StopProducer внутри заканчивают его и уводят в Completed или Stopped, On Exit отрабатывает на любом конце", 0.45f, 0.55f, 0.85f, true, true, 2)]
    [NodeSearchAliases("run", "inline", "attempt", "scope", "try", "запуск", "попытка")]
    [ProducerType(typeof(IProducerTaskDescription), "inline_run")]
    public sealed class InlineRunTaskDescription : ProducerTaskDescription, IProducerBranchOwner
    {
        public const string NodeType = "inline_run";

        [FlowOutput("Body", false)]
        public const string BodyPort = "body";

        [FlowOutput("Completed", false)]
        public const string CompletedPort = "completed";

        [FlowOutput("Stopped", false)]
        public const string StoppedPort = "stopped";

        [FlowOutput("On Exit", true)]
        public const string OnExitPort = "on_exit";

        // PORTED_RVA: 0x44e58b0
        public static readonly FlowPort CompletedFlowPort = new FlowPort("completed");
        public static readonly FlowPort StoppedFlowPort = new FlowPort("stopped");

        // PORTED_RVA: 0x44e57d0
        [FieldExclude]
        [ValueOutput("Result")]
        public object Result => null;

        // PORTED_RVA: 0x44e57d8
        [FieldExclude]
        public ProducerBranchPorts BranchPorts { get; }

        // PORTED_RVA: 0x44e57e0
        public InlineRunTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            BranchPorts = ProducerBranchPorts.ForVisit(descrNode, false);
        }

        // PORTED_RVA: 0x44e5888
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return BranchPorts.AddTo(base.GetFlowOutputSpecs());
        }
    }
}
