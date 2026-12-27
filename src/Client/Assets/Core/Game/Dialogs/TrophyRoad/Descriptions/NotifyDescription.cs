// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.NotifyDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class NotifyDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4e136d4
        public string Title { get; }

        // PORTED_RVA: 0x4e136dc
        public string Description { get; }

        // PORTED_RVA: 0x4e136e4
        public string Icon { get; }

        // PORTED_RVA: 0x4e136ec
        public float Duration { get; }

        // PORTED_RVA: 0x4e136f4
        public string SoundId { get; }

        // PORTED_RVA: 0x4e12f14
        public NotifyDescription(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            Icon = descrNode.GetString("icon", string.Empty);
            SoundId = descrNode.GetString("sound", string.Empty);
            Duration = descrNode.GetFloat("duration", 2f);
        }
    }
}
