// PORTED_CLASS: Assets.Core.Models.Characters.Skins.Descriptions.View.EmptyCustomSkinPreviewSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.Descriptions.View
{
    public class EmptyCustomSkinPreviewSettings : ICustomSkinPreviewSettings
    {
        // PORTED_RVA: 0x5e55884
        public bool IsEmpty => true;

        // PORTED_RVA: 0x5e5588c
        public Vector3 RotationOffset { get; }

        // PORTED_RVA: 0x5e55898
        public Vector3 PositionOffset { get; }

        // PORTED_RVA: 0x5e558a4
        public string PrefabId { get; }

        // PORTED_RVA: 0x5e55620
        public EmptyCustomSkinPreviewSettings()
        {
        }
    }
}
