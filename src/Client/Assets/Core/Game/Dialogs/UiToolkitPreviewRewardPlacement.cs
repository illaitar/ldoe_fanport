// PORTED_CLASS: Assets.Core.Game.Dialogs.UiToolkitPreviewRewardPlacement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    [UxmlObject]
    public sealed class UiToolkitPreviewRewardPlacement
    {
        [Serializable]
        internal sealed class UxmlSerializedData : UnityEngine.UIElements.UxmlSerializedData
        {
            [SerializeField]
            private string RewardId;
            [SerializeField]
            private UiToolkitPreviewPlacement Placement;
            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags RewardId_UxmlAttributeFlags;
            [HideInInspector]
            [SerializeField]
            [UxmlIgnore]
            private UxmlAttributeFlags Placement_UxmlAttributeFlags;

            // PORTED_RVA: 0x4d4593c
            public UxmlSerializedData()
            {
            }

            // PORTED_RVA: 0x4d45c00
            public override object CreateInstance()
            {
                return new UiToolkitPreviewRewardPlacement();
            }

            // PORTED_RVA: 0x4d45c50
            public override void Deserialize(object obj)
            {
                UiToolkitPreviewRewardPlacement target = (UiToolkitPreviewRewardPlacement)obj;
                if (ShouldWriteAttributeValue(RewardId_UxmlAttributeFlags))
                {
                    target.RewardId = RewardId;
                }

                if (ShouldWriteAttributeValue(Placement_UxmlAttributeFlags))
                {
                    target.Placement = Placement;
                }
            }

            // PORTED_RVA: 0x4d45cf0
            [Conditional("UNITY_EDITOR")]
            [RegisterUxmlCache]
            public static void Register()
            {
                UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new[]
                {
                    new UxmlAttributeNames("RewardId", "reward-id", null),
                    new UxmlAttributeNames("Placement", "placement", null)
                });
            }
        }

        // PORTED_RVA: 0x4d45bd0
        // PORTED_RVA: 0x4d45bd8
        [UxmlAttribute]
        public string RewardId { get; set; }

        // PORTED_RVA: 0x4d45be0
        // PORTED_RVA: 0x4d45bf0
        [UxmlAttribute]
        public UiToolkitPreviewPlacement Placement { get; set; }

        // PORTED_RVA: 0x4d459fc
        public UiToolkitPreviewRewardPlacement()
        {
        }
    }
}
