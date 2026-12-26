// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.SpawnTransportTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeHint("Транспорт {transport}")]
    [ProducerType(typeof(IProducerTaskDescription), "spawn_transport")]
    public class SpawnTransportTaskDescription : ProducerTaskDescription
    {
        public const string StateKey = "node";

        // PORTED_RVA: 0x4622454
        [ContentDropdown("transport")]
        [FieldLabel(null)]
        public string Transport { get; }

        // PORTED_RVA: 0x462245c
        [ContentDropdown("location_objects")]
        [FieldLabel("Location Object")]
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x4622464
        [ContentDropdown("poi_spawn_points")]
        [FieldLabel("POI")]
        public string PoiId { get; }

        // PORTED_RVA: 0x462246c
        [FieldLabel(null)]
        public Vector3 Position { get; }

        // PORTED_RVA: 0x4622478
        [FieldLabel("Rotation Y")]
        public float Rotation { get; }

        // PORTED_RVA: 0x4622480
        [DefaultValue(true)]
        [FieldLabel("Once Per Location")]
        public bool OncePerLocation { get; }

        // PORTED_RVA: 0x4622488
        [FieldLabel("Transport State")]
        public IDictionary<string, object> Node { get; }

        // PORTED_RVA: 0x4622490
        public SpawnTransportTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Transport = descrNode.GetString("transport", string.Empty);
            LocationObjectId = descrNode.GetString("location_object_id", string.Empty);
            PoiId = descrNode.GetString("poi_id", string.Empty);
            Position = ParseVector3Field(descrNode, "position", default);
            Rotation = ParseFloatField(descrNode, "rotation", 0f);
            OncePerLocation = ParseBoolField(descrNode, "once_per_location", true);
            Node = descrNode.TryGetNode(StateKey) ?? new Dictionary<string, object>();
        }

        // PORTED_RVA: 0x46226e4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Transport))
            {
                context.ErrorAt("spawn-transport-id", "transport", "Spawn Transport нужен Transport");
            }

            if (Node.ContainsKey("position") || Node.ContainsKey("rotation"))
            {
                context.WarningAt("spawn-transport-state-placement", StateKey, "Position и Rotation в Transport State игнорируются: их задают поля ноды");
            }
        }
    }
}
