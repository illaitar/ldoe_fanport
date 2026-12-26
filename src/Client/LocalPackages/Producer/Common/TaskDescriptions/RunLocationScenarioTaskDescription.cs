// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RunLocationScenarioTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Спавн")]
    [NodeDisplay("Run Location Scenario", "Request включает сценарий на локации: он появляется при каждом её создании, пока его не снимет Release или конец квеста-владельца", 0.2f, 0.7f, 0.5f, true, true, 1)]
    [NodeHint("{location}: {scenario_id}")]
    [ProducerType(typeof(IProducerTaskDescription), "run_location_scenario")]
    public class RunLocationScenarioTaskDescription : ProducerTaskDescription
    {
        [FlowOutput("Out", false)]
        public const string OutPort = "out";

        [FlowOutput("Exists", true)]
        public const string ExistsPort = "exists";

        public const string ModeKey = "mode";
        public const string ReleaseModeToken = "release";

        // PORTED_RVA: 0x4619af0
        public static readonly FlowPort ExistsFlowPort = new FlowPort(ExistsPort);

        private static readonly ProducerFlowPortSpec[] _releaseOutputs = new ProducerFlowPortSpec[]
        {
            new ProducerFlowPortSpec(OutPort, "Out", true)
        };

        // PORTED_RVA: 0x4619344
        [FieldLabel(null)]
        public RunLocationScenarioMode Mode { get; }

        // PORTED_RVA: 0x461934c
        [ContentDropdown("locations")]
        [FieldLabel(null)]
        public string Location { get; }

        // PORTED_RVA: 0x4619354
        [DependentContentDropdown("Location", "locations", "on_request_scenarios")]
        [FieldLabel(null)]
        public ProducerInput<string> ScenarioId { get; }

        // PORTED_RVA: 0x4619360
        [FieldExclude]
        public bool HasExistsConnection { get; }

        // PORTED_RVA: 0x4619368
        public RunLocationScenarioTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Mode = ParseEnumField(descrNode, ModeKey, "request", RunLocationScenarioMode.Request);
            Location = descrNode.GetString("location", string.Empty);
            ScenarioId = StringInput(descrNode, "scenario_id", string.Empty);
            HasExistsConnection = descrNode.TryGetValue("connections", out object rawConnections)
                && RawNode.ToObjectMap(rawConnections) is IDictionary<string, object> connections
                && connections.ContainsKey(ExistsPort);
        }

        // PORTED_RVA: 0x4619614
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return GetFlowOutputSpecs(Mode);
        }

        // PORTED_RVA: 0x461966c
        public static IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs(RunLocationScenarioMode mode)
        {
            if (mode == RunLocationScenarioMode.Release)
            {
                return _releaseOutputs;
            }

            return ProducerNodeSchema.GetStaticFlowOutputSpecs(typeof(RunLocationScenarioTaskDescription));
        }

        // PORTED_RVA: 0x461974c
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Location))
            {
                context.ErrorAt("location-scenario-location", "location", "Run Location Scenario нужна Location");
            }

            if (string.IsNullOrWhiteSpace(ScenarioId.FallbackValue) && !context.HasRootInputBinding("scenario_id"))
            {
                context.ErrorAt("location-scenario-id", "scenario_id", "Run Location Scenario нужен Scenario Id");
            }

            if (Mode == RunLocationScenarioMode.Release && context.HasConnection(ExistsPort))
            {
                context.ErrorAt("location-scenario-exists", ModeKey, "У Release нет выхода Exists: сними с него провод");
            }
        }
    }
}
