// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarAlertGroupTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarAlertGroupTask : ProducerTask<AvatarAlertGroupTaskDescription>
    {
        private int _alerted;

        // PORTED_RVA: 0x462a168
        public override bool IsInstant => true;

        // PORTED_RVA: 0x462a108
        public AvatarAlertGroupTask(AvatarAlertGroupTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x462a170
        protected override void OnStart()
        {
            _alerted = 0;
            string trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel caller = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarAlertGroup");
            LocationModel location = Context.Location;
            if (caller != null && location != null)
            {
                float radius = Description.Radius.Read(Values);
                bool onlyIdle = Description.OnlyIdle.Read(Values);
                bool targetPlayer = caller.TargetPlayer;
                string targetIndex = caller.TargetIndex;
                ILocationObject useTarget = caller.UseTarget.Item;
                if (targetPlayer || !string.IsNullOrEmpty(targetIndex) || useTarget != null)
                {
                    HashSet<CharacterModel> visited = new HashSet<CharacterModel>();
                    foreach (string tag in Description.Tags)
                    {
                        if (location.Characters.CharactersByTags.TryGetValue(tag, out HashSet<CharacterModel> group))
                        {
                            foreach (CharacterModel member in group)
                            {
                                if (visited.Add(member) && member != caller && ProducerAvatars.IsAlive(member))
                                {
                                    if (radius > 0f && (member.Position - caller.Position).sqrMagnitude > radius * radius)
                                    {
                                        continue;
                                    }

                                    if (!onlyIdle || !HasTarget(member))
                                    {
                                        Share(member, targetPlayer, targetIndex, useTarget);
                                        _alerted++;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            Publish();
            Complete();
        }

        // PORTED_RVA: 0x462a7c8
        private void Publish()
        {
            Outputs.Set(Description.Id, new FlowPort(AvatarAlertGroupTaskDescription.AlertedOutput), _alerted);
        }

        // PORTED_RVA: 0x462a898
        private static bool HasTarget(CharacterModel member)
        {
            return member.TargetPlayer || !string.IsNullOrEmpty(member.TargetIndex) || member.UseTarget.Item != null;
        }

        // PORTED_RVA: 0x462a90c
        private static void Share(CharacterModel member, bool targetPlayer, string targetIndex, ILocationObject useTarget)
        {
            if (targetPlayer)
            {
                member.SetPlayerTarget();
            }
            else if (!string.IsNullOrEmpty(targetIndex))
            {
                member.SetTarget(targetIndex);
            }
            else
            {
                member.UseTarget.Item = useTarget;
            }
        }

        // PORTED_RVA: 0x462a9c8
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? string.Format("Позвал: {0}", _alerted) : null;
        }
    }
}
