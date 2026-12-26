// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.BattlerTransportPreviewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BattlerGarage
{
    public class BattlerTransportPreviewDescription : Description
    {
        public int MinAvailableLevel { get; }
        public int GradeView { get; }
        public string PreviewPrefab { get; }
        public Vector3 OffsetPosition { get; }
        public Vector3 Rotation { get; }
        public float Scale { get; }

        // PORTED_RVA: 0x52ae2cc
        public BattlerTransportPreviewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            MinAvailableLevel = descrNode.GetInt("min_available_level", 0);
            GradeView = descrNode.GetInt("grade_view", 0);
            PreviewPrefab = descrNode.GetString("preview_prefab", "");
            OffsetPosition = descrNode.GetVector3("offset_position", Vector3.zero);
            Rotation = descrNode.GetVector3("rotation", Vector3.zero);
            Scale = descrNode.GetFloat("scale", 1f);
        }
    }
}
