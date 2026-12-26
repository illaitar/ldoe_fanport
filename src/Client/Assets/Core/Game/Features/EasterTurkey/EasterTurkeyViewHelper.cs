// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyViewHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public static class EasterTurkeyViewHelper
    {
        // PORTED_RVA: 0x4869490
        public static CharacterModel SpawnTurkey(GameManager manager, LocationModel location, string avatarId, Vector3 position, float rotation, string behaviour)
        {
            Characters characters = location.Get<Characters>("characters");
            AvatarDescription avatarDescription = manager.References.Avatars[avatarId];
            AvatarViewDescription avatarViewDescription = manager.References.AvatarsView[avatarId];
            string uniqueIndex = characters.GetNewUniqueIndex();
            CharacterModel character = new CharacterModel(uniqueIndex, avatarDescription, location.Context, EmptyRaw.Default);
            character.Init(
                avatarViewDescription.Name,
                location.Context.Player.TsNow.Now,
                Random.Range(0, avatarViewDescription.PrefabsLocationAddressable.Count),
                location,
                location.Context.Player,
                string.Empty);
            character.SetRotation(new Vector3(0f, rotation, 0f));
            if (!string.IsNullOrEmpty(behaviour))
            {
                character.SetBehaviour(behaviour);
            }

            characters.AddCreatedAvatar(character, position);
            character.InitPosition();
            return character;
        }
    }
}
