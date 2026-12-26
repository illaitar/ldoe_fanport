// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.FurnitureSpotTaskDescription
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Поведение")]
    [NodeDisplay("Furniture Spot", "Находит ближайшую мебель базы, объект или ресурс локации из списков и отдаёт, нашлось ли что-то, где встать рядом и куда смотреть", 0.55f, 0.45f, 0.3f, true, true, 2)]
    [NodeSearchAliases("furniture", "мебель", "workbench", "верстак", "станок", "bonfire", "костёр", "spot", "место", "base", "база", "object", "объект", "bush", "куст")]
    [ProducerType(typeof(IProducerTaskDescription), "furniture_spot")]
    [ValueNode]
    public sealed class FurnitureSpotTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "furniture_spot";

        // PORTED_RVA: 0x44d9c30
        public static readonly FlowPort FoundPort = new FlowPort("found");
        public static readonly FlowPort SpotPort = new FlowPort("spot");
        public static readonly FlowPort CenterPort = new FlowPort("center");

        // PORTED_RVA: 0x44d93f4
        [ContentDropdownList("builder_furnitures")]
        [FieldLabel(null)]
        public List<string> Furniture { get; }

        // PORTED_RVA: 0x44d93fc
        [ContentDropdownList("location_objects")]
        [FieldLabel("Location Objects")]
        public List<string> Objects { get; }

        // PORTED_RVA: 0x44d9404
        [FieldLabel(null)]
        public Vector3 Around { get; }

        // PORTED_RVA: 0x44d9410
        [FieldLabel(null)]
        public ProducerInput<float> Radius { get; }

        // PORTED_RVA: 0x44d941c
        [FieldLabel(null)]
        public ProducerInput<float> Offset { get; }

        // PORTED_RVA: 0x44d9428
        [FieldExclude]
        [ValueOutput("Found")]
        public bool Found => false;

        // PORTED_RVA: 0x44d9430
        [FieldExclude]
        [ValueOutput("Spot")]
        public Vector3 Spot => Vector3.zero;

        // PORTED_RVA: 0x44d9474
        [FieldExclude]
        [ValueOutput("Center")]
        public Vector3 Center => Vector3.zero;

        // PORTED_RVA: 0x44d94b8
        public FurnitureSpotTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Furniture = descrNode.GetStringList("furniture");
            Objects = descrNode.GetStringList("objects");
            Around = ParseVector3Field(descrNode, "around", default);
            Radius = FloatInput(descrNode, "radius", 15f);
            Offset = FloatInput(descrNode, "offset", 0.3f);
        }

        // PORTED_RVA: 0x44d9648
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x44d9658
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (Furniture.Count == 0 && Objects.Count == 0)
            {
                context.ErrorAt("furniture-spot-furniture", "furniture", "Furniture Spot нужен хотя бы один id мебели или объекта локации, которые он ищет");
            }

            if (Furniture.Exists(string.IsNullOrWhiteSpace))
            {
                context.WarningAt("furniture-spot-furniture-empty", "furniture", "В Furniture есть пустая строка: её нода пропускает");
            }

            if (Objects.Exists(string.IsNullOrWhiteSpace))
            {
                context.WarningAt("furniture-spot-objects-empty", "objects", "В Location Objects есть пустая строка: её нода пропускает");
            }

            if (Radius.FallbackValue <= 0f && !context.HasRootInputBinding("radius"))
            {
                context.ErrorAt("furniture-spot-radius", "radius", "Radius должен быть больше нуля: дальше него от Around мебель и объекты не ищутся");
            }

            if (Offset.FallbackValue < 0f && !context.HasRootInputBinding("offset"))
            {
                context.ErrorAt("furniture-spot-offset", "offset", "Offset не может быть меньше нуля: на столько метров Spot отступает от найденного в сторону Around");
            }
        }
    }
}
