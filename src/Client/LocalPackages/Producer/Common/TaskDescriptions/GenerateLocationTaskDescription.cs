// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.GenerateLocationTaskDescription
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [ProducerType(typeof(IProducerTaskDescription), "generate_location")]
    public class GenerateLocationTaskDescription : ProducerTaskDescription
    {
        // PORTED_RVA: 0x44e4a8c
        [FieldExclude]
        public IDictionary<string, object> LocationConfig { get; }

        // PORTED_RVA: 0x44e4a94
        [FieldExclude]
        public IDictionary<string, object> LocationViewConfig { get; }

        // PORTED_RVA: 0x44e4a9c
        [FieldExclude]
        public List<Vector2> SpawnPoints { get; }

        // PORTED_RVA: 0x44e4aa4
        [ContentDropdown("event_3d_models")]
        [FieldLabel(null)]
        public string Event3dModel { get; }

        // PORTED_RVA: 0x44e4aac
        [FieldLabel(null)]
        public string LocationName { get; }

        // PORTED_RVA: 0x44e4ab4
        [FieldLabel("Cleanup On End")]
        public bool CleanupOnEnd { get; }

        // PORTED_RVA: 0x44e4abc
        public GenerateLocationTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            LocationConfig = descrNode.TryGetNode("location");
            LocationViewConfig = descrNode.TryGetNode("location_view");
            try
            {
                SpawnPoints = descrNode.TryGetNode("spawn_points").GetVector2List("points");
            }
            catch (Exception ex)
            {
                SpawnPoints = new List<Vector2>();
                AddParseDiagnostic("spawn_points.points", "Некорректный список точек спавна: " + ex.Message);
            }

            Event3dModel = descrNode.GetString("event_3d_model", "airdrop_3d_point");
            LocationName = descrNode.GetString("location_name", string.Empty);
            CleanupOnEnd = ParseBoolField(descrNode, "cleanup_on_end", false);
        }

        // PORTED_RVA: 0x44e4de4
        public override void Validate(IProducerNodeValidationContext context)
        {
            if ((LocationConfig == null || LocationConfig.Count == 0) && !context.HasAnyInputBindingUnder("location"))
            {
                context.ErrorAt("generated-location-config", "location", "Generate Location нужен конфиг Location");
            }

            if ((SpawnPoints == null || SpawnPoints.Count == 0) && !context.HasAnyInputBindingUnder("spawn_points"))
            {
                context.ErrorAt("generated-location-spawn-points", "spawn_points", "Generate Location нужна хотя бы одна точка Spawn Point");
            }
        }
    }
}
