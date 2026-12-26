// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.LoopTaskDescription
using System.Collections.Generic;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поток")]
    [NodeDisplay("Loop", "Повторяет Body: без конца, если Max Iterations 0, или заданное число раз; Break Condition прерывает цикл и уводит в Done", 0.6f, 0.4f, 0.8f, true, true, 1)]
    [NodeSearchAliases("repeat", "cycle", "iterate")]
    [ProducerType(typeof(IProducerTaskDescription), "loop")]
    public class LoopTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "loop";
        public const string MaxIterationsKey = "max_iterations";
        public const string IterationDelayKey = "iteration_delay";
        public const string BreakConditionKey = "break_condition";

        [FlowOutput(null, false)]
        public const string BodyPort = "body";

        [FlowOutput(null, false)]
        public const string DonePort = "done";

        // PORTED_RVA: 0x44e70cc
        public static readonly FlowPort BodyFlowPort = new FlowPort("body");
        public static readonly FlowPort DoneFlowPort = new FlowPort("done");

        [FieldLabel(null)]
        public ProducerInput<int> maxIterations;

        [FieldLabel("Iteration Delay (s)")]
        public ProducerInput<float> iterationDelay;

        [BoolDropdown]
        [FieldLabel("Skip Condition")]
        public ProducerInput<bool> skipCondition;

        [BoolDropdown]
        [FieldLabel("Break Condition")]
        public ProducerInput<bool> breakCondition;

        // PORTED_RVA: 0x44e6954
        [FieldExclude]
        public bool IsEndless =>
            !HasRootInputBinding("max_iterations")
            && maxIterations.FallbackValue < 1
            && !HasRootInputBinding("break_condition")
            && !breakCondition.FallbackValue;

        // PORTED_RVA: 0x44e67e8
        public LoopTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            maxIterations = IntInput(descrNode, "max_iterations", 0);
            iterationDelay = FloatInput(descrNode, "iteration_delay", 0f);
            skipCondition = BoolInput(descrNode, "skip_condition", false);
            breakCondition = BoolInput(descrNode, "break_condition", false);
        }

        // PORTED_RVA: 0x44e6a00
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            IReadOnlyList<ProducerFlowPortSpec> specs = base.GetFlowOutputSpecs();
            if (!IsEndless)
            {
                return specs;
            }

            List<ProducerFlowPortSpec> result = new List<ProducerFlowPortSpec>();
            foreach (ProducerFlowPortSpec spec in specs)
            {
                result.Add(spec.Key == "done" ? new ProducerFlowPortSpec(spec.Key, spec.DisplayName, false) : spec);
            }

            return result;
        }

        // PORTED_RVA: 0x44e6df4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (!context.HasRootInputBinding("max_iterations") && maxIterations.FallbackValue < 0)
            {
                context.WarningAt("loop-max-iterations", "max_iterations", "Отрицательное число итераций читается как бесконечный цикл: поставь 0, чтобы это было видно явно");
            }

            if (!context.HasRootInputBinding("iteration_delay")
                && (iterationDelay.FallbackValue < 0f || float.IsNaN(iterationDelay.FallbackValue) || float.IsInfinity(iterationDelay.FallbackValue)))
            {
                context.ErrorAt("loop-iteration-delay", "iteration_delay", "Задержка между итерациями должна быть конечным неотрицательным числом");
            }
        }
    }
}
