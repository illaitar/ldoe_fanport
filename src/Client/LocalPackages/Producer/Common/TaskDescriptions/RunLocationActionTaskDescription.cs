// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.RunLocationActionTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeDisplay("Run Location Action", "Запускает action локации от игрока, от отслеживаемой цели или от игрока на отслеживаемую цель", 0.8f, 0.45f, 0.25f, true, true, 1)]
    [ProducerType(typeof(IProducerTaskDescription), "run_location_action")]
    public class RunLocationActionTaskDescription : ProducerTaskDescription
    {
        public const string FailedPort = "failed";
        public const string FailedOutputKey = "failed_output";

        // PORTED_RVA: 0x46192b8
        public static readonly FlowPort FailedFlowPort = new FlowPort(FailedPort);

        // PORTED_RVA: 0x46189ec
        [ContentDropdown("location_actions")]
        [FieldLabel("Action")]
        public string ActionId { get; }

        // PORTED_RVA: 0x46189f4
        [FieldLabel(null)]
        public LocationActionTarget Target { get; }

        // PORTED_RVA: 0x46189fc
        [FieldLabel("Tracking Key")]
        [ShowWhen("Target", new object[] { "target", "player_to_tracked" })]
        [TrackingKey]
        public string TrackingKey { get; }

        // PORTED_RVA: 0x4618a04
        [FieldLabel("Action Target")]
        [FieldPlaceholder("uid объекта или персонажа")]
        public ProducerInput<string> ActionTarget { get; }

        // PORTED_RVA: 0x4618a10
        [FieldLabel("Wait For End")]
        public bool WaitForEnd { get; }

        // PORTED_RVA: 0x4618a18
        [FieldLabel("Failed Output")]
        public bool FailedOutput { get; }

        // PORTED_RVA: 0x4618a20
        public RunLocationActionTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            Target = ParseEnumField(descrNode, "target", "player", LocationActionTarget.Player);
            TrackingKey = descrNode.GetString("tracking_key", string.Empty);
            ActionTarget = StringInput(descrNode, "action_target", string.Empty);
            WaitForEnd = descrNode.GetBool("wait_for_end", false);
            FailedOutput = descrNode.GetBool(FailedOutputKey, false);
        }

        // PORTED_RVA: 0x4618c1c
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return GetFlowOutputSpecs(FailedOutput);
        }

        // PORTED_RVA: 0x4618c78
        public static IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs(bool failedOutput)
        {
            IReadOnlyList<ProducerFlowPortSpec> staticSpecs = ProducerNodeSchema.GetStaticFlowOutputSpecs(typeof(RunLocationActionTaskDescription));
            if (!failedOutput)
            {
                return staticSpecs;
            }

            List<ProducerFlowPortSpec> list = new List<ProducerFlowPortSpec>(staticSpecs);
            list.Add(new ProducerFlowPortSpec(FailedPort, "Failed", true));
            return list;
        }

        // PORTED_RVA: 0x4618e60
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = !WaitForEnd;
            return true;
        }

        // PORTED_RVA: 0x4618e74
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(ActionId) && !context.HasRootInputBinding("action_id"))
            {
                context.ErrorAt("location-action-id", "action_id", "Run Location Action нужен Action Id");
            }

            if (!FailedOutput && context.HasConnection(FailedPort))
            {
                context.ErrorAt("location-action-failed-output", FailedOutputKey, "Провод на Failed без галки Failed Output никогда не сработает: включи Failed Output или сними провод");
            }

            if (Target != LocationActionTarget.Player)
            {
                ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey, true);
                if (string.IsNullOrWhiteSpace(TrackingKey) && !context.HasRootInputBinding("tracking_key"))
                {
                    context.ErrorAt("location-action-tracking-key", "tracking_key", "Run Location Action по отслеживаемым сущностям нужен Tracking Key");
                }
            }
        }
    }
}
