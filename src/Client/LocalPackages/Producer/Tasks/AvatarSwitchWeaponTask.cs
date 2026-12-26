// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarSwitchWeaponTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarSwitchWeaponTask : ProducerTask<AvatarSwitchWeaponTaskDescription>
    {
        // PORTED_RVA: 0x479178c
        public override bool IsInstant => true;

        // PORTED_RVA: 0x479172c
        public AvatarSwitchWeaponTask(AvatarSwitchWeaponTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x4791794
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarSwitchWeapon");
            string weaponId = Description.Weapon.Read(Values);
            if (character != null && !string.IsNullOrEmpty(weaponId))
            {
                character.SwitchDefaultWeapon(weaponId, false);
            }

            Complete();
        }
    }
}
