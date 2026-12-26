// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsAvatarKillEventSourceDescription
using Extensions;

namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsAvatarKillEventSourceDescription : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventSourceDescription
    {
        private sealed class Tracker : global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventTrackerBase<global::Assets.Core.Manager.GpgsGameStats.GpgsAvatarKillEventSourceDescription>
        {
            // PORTED_RVA: 0x58673fc
            public Tracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription gameStatEvent, global::Assets.Core.Manager.GpgsGameStats.GpgsAvatarKillEventSourceDescription description)
                : base(gameStatEvent, description)
            {
            }

            // PORTED_RVA: 0x58675ac
            protected override void OnInit()
            {
                if (Manager?.Player?.PlayerBattleModel != null)
                {
                    Manager.Player.PlayerBattleModel.OnKill += OnKill;
                }
            }

            // PORTED_RVA: 0x58676cc
            protected override void OnDispose()
            {
                if (Manager?.Player?.PlayerBattleModel != null)
                {
                    Manager.Player.PlayerBattleModel.OnKill -= OnKill;
                }
            }

            // PORTED_RVA: 0x58677ec
            private void OnKill(string enemyId, string weaponId, global::UnityEngine.Vector3 sourcePosition)
            {
                if (!TryGetTags(enemyId, out global::System.Collections.Generic.HashSet<string> tags))
                {
                    return;
                }

                if (!Description.TryResolveKind(tags, out string kind))
                {
                    return;
                }

                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder builder = NewEvent();
                builder.Add(EnemyKindProperty, kind);
                builder.Add(IsBossProperty, Description.IsBoss(enemyId));
                Report(builder);
            }

            // PORTED_RVA: 0x586792c
            private bool TryGetTags(string avatarId, out global::System.Collections.Generic.HashSet<string> tags)
            {
                tags = null;
                if (string.IsNullOrEmpty(avatarId))
                {
                    return false;
                }

                if (Manager?.References?.Avatars == null)
                {
                    return false;
                }

                if (!Manager.References.Avatars.TryGetValue(avatarId, out global::Assets.Core.Models.Avatar.AvatarDescription avatarDescription))
                {
                    return false;
                }

                tags = avatarDescription.Tags;
                return true;
            }
        }

        private const string EnemyKindProperty = "enemy_kind";
        private const string IsBossProperty = "is_boss";

        // PORTED_RVA: 0x586745c
        private static readonly global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[] DeclaredProperties = new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty[]
        {
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(EnemyKindProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String),
            new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty(IsBossProperty, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Bool),
        };

        private readonly global::System.Collections.Generic.IDictionary<string, string> _kinds;
        private readonly global::System.Collections.Generic.HashSet<string> _bossAvatars;

        // PORTED_RVA: 0x5866e38
        public override global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> Properties => DeclaredProperties;

        // PORTED_RVA: 0x5866e90
        public GpgsAvatarKillEventSourceDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _kinds = descrNode.TryGetDictionary("kinds");
            _bossAvatars = descrNode.GetHashSetString("boss_avatars");
        }

        // PORTED_RVA: 0x5866fc4
        public bool TryResolveKind(global::System.Collections.Generic.ICollection<string> avatarTags, out string kind)
        {
            kind = null;
            if (avatarTags == null)
            {
                return false;
            }

            foreach (global::System.Collections.Generic.KeyValuePair<string, string> pair in _kinds)
            {
                if (avatarTags.Contains(pair.Key))
                {
                    kind = pair.Value;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x586733c
        public bool IsBoss(string avatarId)
        {
            return _bossAvatars.Contains(avatarId);
        }

        // PORTED_RVA: 0x5867394
        public override global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventTracker CreateTracker(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventDescription description)
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsAvatarKillEventSourceDescription.Tracker(description, this);
        }
    }
}
