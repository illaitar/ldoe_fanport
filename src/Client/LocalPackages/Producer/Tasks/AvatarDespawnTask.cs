// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarDespawnTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarDespawnTask : ProducerTask<AvatarDespawnTaskDescription>
    {
        // PORTED_RVA: 0x462c984
        public override bool IsInstant => true;

        // PORTED_RVA: 0x462c924
        public AvatarDespawnTask(AvatarDespawnTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x462c98c
        protected override void OnStart()
        {
            string trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarDespawn");
            if (character != null)
            {
                ProducerAvatars.CancelActions(character, Context);
                LocationModel location = Context.Location;
                if (location != null)
                {
                    location.Characters.TryRemoveAvatar(character);
                }
            }

            Complete();
        }
    }
}
