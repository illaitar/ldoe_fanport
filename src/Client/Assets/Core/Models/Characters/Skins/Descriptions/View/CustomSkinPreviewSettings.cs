// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.CustomSkinPreviewSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public class CustomSkinPreviewSettings : ICustomSkinPreviewSettings
    {
        // PORTED_RVA: 0x5e55734
        public bool IsEmpty => false;

        // PORTED_RVA: 0x5e5573c
        public Vector3 RotationOffset { get; }

        // PORTED_RVA: 0x5e55748
        public Vector3 PositionOffset { get; }

        // PORTED_RVA: 0x5e55754
        public string PrefabId { get; }

        // PORTED_RVA: 0x5e55628
        public CustomSkinPreviewSettings(IDictionary<string, object> customPreviewNode)
        {
            PrefabId = customPreviewNode.GetString("prefab", string.Empty);
            PositionOffset = customPreviewNode.GetVector3("position_offset");
            RotationOffset = customPreviewNode.GetVector3("rotation_offset");
        }

        // PORTED_RVA: 0x5e5575c
        private void DebugAddressables()
        {
        }
    }
}
