// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.LocationSetupTaskDescription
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
    [NodeDisplay("Location Setup", "Подготовка локации к задачам квеста: спавны, NPC, двери. Out идёт сразу; с этого места цепочки, пока не выполнена задача Until, на визите на Location On Generation идёт один раз на генерацию локации для того, что сохраняется с ней, а Body и Watcher — на каждом визите; On Exit — когда визит кончился", 0.55f, 0.75f, 0.45f, true, true, 2)]
    [NodeHint("{location|везде} до {until}")]
    [NodeSearchAliases("location_setup", "setup", "scene", "stage", "npc", "spawn", "quest", "generation", "reset", "подготовка", "локация", "сцена", "квест", "генерация", "сброс")]
    [ProducerType(typeof(IProducerTaskDescription), "location_setup")]
    public sealed class LocationSetupTaskDescription : ProducerTaskDescription, IProducerBranchOwner
    {
        public const string NodeType = "location_setup";

        [FlowOutput("On Generation", true)]
        public const string GenerationPort = "generation";

        [FlowOutput("Body", true)]
        public const string BodyPort = "body";

        [FlowOutput("Out", false)]
        public const string OutPort = "out";

        [FlowOutput("On Exit", true)]
        public const string OnExitPort = "on_exit";

        // PORTED_RVA: 0x44e5dd8
        public static readonly FlowPort OutFlowPort = new FlowPort("out");

        // PORTED_RVA: 0x44e59f8
        [FieldLabel(null)]
        [FieldPlaceholder("везде")]
        public string Location { get; }

        // PORTED_RVA: 0x44e5a00
        [FieldLabel(null)]
        [FieldPlaceholder("выбери цель")]
        [GraphObjective]
        public string Until { get; }

        // PORTED_RVA: 0x44e5a08
        [FieldExclude]
        public ProducerBranchPorts BranchPorts { get; }

        // PORTED_RVA: 0x44e5a10
        public LocationSetupTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Location = descrNode.GetString("location", string.Empty);
            Until = descrNode.GetString("until", string.Empty);
            BranchPorts = ProducerBranchPorts.ForVisit(descrNode, true);
        }

        // PORTED_RVA: 0x44e5b44
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Until))
            {
                context.ErrorAt("location-setup-until", "until", "У Location Setup нет задачи Until: без неё подготовка не знает, когда кончиться");
            }

            if (context.HasConnection("generation") && string.IsNullOrWhiteSpace(Location))
            {
                context.ErrorAt("location-setup-generation", "location", "On Generation нужна локация: без Location не у чего считать генерации. Выбери локацию или перенеси ветку в Body");
            }
        }

        // PORTED_RVA: 0x44e5db0
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return BranchPorts.AddTo(base.GetFlowOutputSpecs());
        }
    }
}
