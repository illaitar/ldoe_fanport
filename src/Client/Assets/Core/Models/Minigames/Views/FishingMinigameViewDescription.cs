// PORTED_CLASS: Assets.Core.Models.Minigames.Views.FishingMinigameViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Minigames.Views
{
    public class FishingMinigameViewDescription : MinigameViewDescription
    {
        public Vector3 LeftOffset { get; }
        public Vector3 RightOffset { get; }

        // PORTED_RVA: 0x5ccdfe0
        public FishingMinigameViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LeftOffset = descrNode.GetVector3("left_offset");
            RightOffset = descrNode.GetVector3("right_offset");
        }
    }
}
