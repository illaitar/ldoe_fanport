// PORTED_CLASS: Assets.Core.Models.Characters.DeathReason
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;

namespace Assets.Core.Models.Characters
{
    public class DeathReason : IDeathReason
    {
        private readonly string[] _avatarsWhichKillIsAccident = new[] { "player", "drone_provider" };

        // PORTED_RVA: 0x5e4c358
        public bool IsViolentDeath { get; }

        // PORTED_RVA: 0x5e4c360
        public bool IsAccidentDeathFromAvatar { get; }

        // PORTED_RVA: 0x5e4c368
        public bool IsDeathFromBot { get; }

        // PORTED_RVA: 0x5e4c370
        public HitSource HitSource { get; }

        // PORTED_RVA: 0x5e4c378
        public CharacterModel LastHitCharacter { get; }

        // PORTED_RVA: 0x5e4c380
        public string LastHitCharacterName { get; }

        // PORTED_RVA: 0x5e4c388
        public string LastHitWeaponId { get; }

        // PORTED_RVA: 0x5e4c390
        public string OverrideWeaponIdForAnalytic { get; }

        // PORTED_RVA: 0x5e4c398
        public WeaponInventoryStack LastHitWeaponStack { get; }

        // PORTED_RVA: 0x5e3e3a0
        public DeathReason()
        {
            HitSource = 0;
            LastHitCharacter = null;
            IsViolentDeath = false;
            LastHitCharacterName = string.Empty;
            LastHitWeaponId = "environment";
            OverrideWeaponIdForAnalytic = null;
            IsAccidentDeathFromAvatar = false;
            IsDeathFromBot = false;
        }

        // PORTED_RVA: 0x5e457b8
        public DeathReason(EntityContext context, HitSource hitSource, CharacterModel lastHitCharacter, WeaponDescription lastHitWeapon, WeaponInventoryStack lastHitWeaponStack, string overrideWeaponIdForAnalytic)
        {
            LastHitCharacter = lastHitCharacter;
            HitSource = hitSource;
            IsViolentDeath = LastHitCharacter != null;
            LastHitCharacterName = LastHitCharacter?.Name ?? string.Empty;
            LastHitWeaponId = lastHitWeapon?.Id ?? "environment";
            LastHitWeaponStack = lastHitWeaponStack;
            OverrideWeaponIdForAnalytic = overrideWeaponIdForAnalytic;

            if (LastHitCharacter != null)
            {
                AvatarViewDescription avatarView = context.References.AvatarsView[LastHitCharacter.AvatarDescription.Id];
                if (avatarView != null)
                {
                    IsAccidentDeathFromAvatar = _avatarsWhichKillIsAccident.Contains(avatarView.Id);
                    IsDeathFromBot = avatarView.IsBot;
                    return;
                }
            }

            IsAccidentDeathFromAvatar = false;
            IsDeathFromBot = false;
        }
    }
}
