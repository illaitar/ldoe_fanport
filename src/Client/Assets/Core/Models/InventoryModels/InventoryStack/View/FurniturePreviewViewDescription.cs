// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.View.FurniturePreviewViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.InventoryModels.InventoryStack.View
{
    public class FurniturePreviewViewDescription : Description.Description
    {
        // PORTED_RVA: 0x5da8138
        public string PreviewName { get; }

        // PORTED_RVA: 0x5da8140
        public Vector3 PreviewScale { get; }

        // PORTED_RVA: 0x5da814c
        public Vector3 PreviewRotation { get; }

        // PORTED_RVA: 0x5da8158
        public Vector3 PreviewOffset { get; }

        // PORTED_RVA: 0x5da8164
        public Vector2 RotationLimits { get; }

        // PORTED_RVA: 0x5da816c
        public bool HasRotationLimits { get; }

        // PORTED_RVA: 0x5da8174
        public string PreviewPrefabBundle { get; }

        // PORTED_RVA: 0x5da817c
        public string Workbench { get; }

        // PORTED_RVA: 0x5da8184
        public FurniturePreviewViewDescription(IDictionary<string, object> previewNode)
            : base(string.Empty, previewNode)
        {
            PreviewName = previewNode.GetString("preview_name", "");
            PreviewScale = previewNode.GetVector3("preview_scale", Vector3.one);
            PreviewRotation = previewNode.GetVector3("preview_rotation", Vector3.zero);
            PreviewOffset = previewNode.GetVector3("preview_offset", Vector3.zero);
            PreviewPrefabBundle = previewNode.GetString("preview_prefab_bundle", "");
            Workbench = previewNode.GetString("workbench", "");
            HasRotationLimits = previewNode.ContainsKey("rotation_limits");
            if (HasRotationLimits)
            {
                RotationLimits = previewNode.GetVector2("rotation_limits", new Vector2(-180f, 180f));
            }
        }

        // PORTED_RVA: 0x5da8488
        private void DebugAddressables()
        {
        }
    }
}
