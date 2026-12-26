// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAvatarTagKillsProgressDescription
using System.Collections.Generic;
using Assets.Core.Manager.Gpgs;
using Extensions;
using UnityEngine;

namespace Assets.Core.Manager.GpgsAchievements
{
    internal sealed class GpgsAvatarTagKillsProgressDescription : GpgsAchievementProgressDescription
    {
        private sealed class Tracker : GpgsAchievementProgressTrackerBase<GpgsAvatarTagKillsProgressDescription>
        {
            // PORTED_RVA: 0x5894038
            public Tracker(GpgsAchievementDescription achievement, GpgsAvatarTagKillsProgressDescription description)
                : base(achievement, description)
            {
            }

            // PORTED_RVA: 0x5894098
            protected override void OnInit()
            {
                if (Manager?.Player?.PlayerBattleModel == null)
                {
                    return;
                }
                Manager.Player.PlayerBattleModel.OnKill += OnPlayerKill;
            }

            // PORTED_RVA: 0x58941b8
            protected override void OnDispose()
            {
                if (Manager?.Player?.PlayerBattleModel == null)
                {
                    return;
                }
                Manager.Player.PlayerBattleModel.OnKill -= OnPlayerKill;
            }

            // PORTED_RVA: 0x58942d8
            private void OnPlayerKill(string enemyId, string weaponId, Vector3 sourcePosition)
            {
                if (GpgsAvatarHelper.HasTag(Manager, enemyId, Description.AvatarTag))
                {
                    AddProgress(1);
                }
            }
        }

        // PORTED_RVA: 0x5893f3c
        public string AvatarTag { get; }

        // PORTED_RVA: 0x5893f44
        public GpgsAvatarTagKillsProgressDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            AvatarTag = descrNode.GetString("avatar_tag", "");
        }

        // PORTED_RVA: 0x5893fd0
        public override IGpgsAchievementProgressTracker CreateTracker(GpgsAchievementDescription achievement)
        {
            return new Tracker(achievement, this);
        }
    }
}
