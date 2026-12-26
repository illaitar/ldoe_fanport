// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarTuneTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarTuneTask : ProducerTask<AvatarTuneTaskDescription>
    {
        // PORTED_RVA: 0x4791930
        public override bool IsInstant => true;

        // PORTED_RVA: 0x47918d0
        public AvatarTuneTask(AvatarTuneTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4791938
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarTune");
            if (character != null)
            {
                ApplyWeapon(character);
                ApplyStats(character, Description.Stats);
                ApplyStates(character, Description.States);
            }

            Complete();
        }

        // PORTED_RVA: 0x4791a60
        private void ApplyWeapon(CharacterModel character)
        {
            string weaponId = Description.Weapon.Read(Values);
            if (!string.IsNullOrEmpty(weaponId))
            {
                character.SwitchDefaultWeapon(weaponId, false);
            }
        }

        // PORTED_RVA: 0x4791b2c
        internal static void ApplyStats(CharacterModel character, IReadOnlyList<AvatarStatEntry> stats)
        {
            foreach (AvatarStatEntry entry in stats)
            {
                if (string.IsNullOrEmpty(entry.Stat))
                {
                    continue;
                }

                if (character.Stats.TryGetValue(entry.Stat, out IResource resource))
                {
                    double next = AvatarStatEntry.Apply(entry.Operation, resource.GetAmount(), entry.Value);
                    resource.SetAmount(next);
                }
            }
        }

        // PORTED_RVA: 0x4791f9c
        internal static void ApplyStates(CharacterModel character, IReadOnlyList<AvatarStateEntry> states)
        {
            foreach (AvatarStateEntry entry in states)
            {
                if (string.IsNullOrEmpty(entry.State))
                {
                    continue;
                }

                if (entry.Enabled)
                {
                    character.States.Activate(entry.State);
                }
                else
                {
                    character.States.Deactivate(entry.State);
                }
            }
        }
    }
}
