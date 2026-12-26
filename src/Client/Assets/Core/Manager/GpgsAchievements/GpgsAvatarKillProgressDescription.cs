// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAvatarKillProgressDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsAvatarKillProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsAvatarKillProgressDescription>
        {
            // PORTED_RVA: 0x5893bb8
            public Tracker(GpgsAchievementDescription achievement, GpgsAvatarKillProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5893c18
            protected override void OnInit()
            {
                if (Description.AvatarIds.Count == 0 || Manager?.Player?.PlayerBattleModel == null)
                {
                    return;
                }
                Manager.Player.PlayerBattleModel.OnKill += OnPlayerKill;
            }

            // PORTED_RVA: 0x5893d68
            protected override void OnDispose()
            {
                if (Manager?.Player?.PlayerBattleModel == null)
                {
                    return;
                }
                Manager.Player.PlayerBattleModel.OnKill -= OnPlayerKill;
            }

            // PORTED_RVA: 0x5893e88
            private void OnPlayerKill(string enemyId, string weaponId, Vector3 sourcePosition)
            {
                if (Description.AvatarIds.Count == 0 || !Description.AvatarIds.Contains(enemyId))
                {
                    return;
                }
                SetProgressAtLeast(1);
            }
        }

        // PORTED_RVA: 0x58939ec
        public HashSet<string> AvatarIds { get; }

        // PORTED_RVA: 0x58939f4
        public GpgsAvatarKillProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            AvatarIds = new HashSet<string>(descrNode.GetStringList("avatar_ids"));
            string avatarId = descrNode.GetString("avatar_id", "");
            if (!string.IsNullOrEmpty(avatarId))
            {
                AvatarIds.Add(avatarId);
            }
        }

        // PORTED_RVA: 0x5893b50
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
