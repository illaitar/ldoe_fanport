// PORTED_CLASS: Assets.Core.Models.Characters.Characters
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.Characters
{
    public class Characters : IndexedCollection<CharacterModel, CharactersContext>
    {
        // PORTED_RVA: 0x5e4a650
        // PORTED_RVA: 0x5e4a6ec
        public event CharactersHandler Created;

        // PORTED_RVA: 0x5e4a788
        public Dictionary<string, HashSet<CharacterModel>> CharactersByTags { get; }

        // PORTED_RVA: 0x5e4a790
        public Dictionary<string, HashSet<CharacterModel>> CharactersByIDs { get; }

        // PORTED_RVA: 0x5e4a798
        public Characters(LocationModel locationModel, ITsNow tsNow, EntityContext entityContext, IDictionary<string, object> initNode)
            : base(locationModel, tsNow, new CharactersContext(entityContext), initNode)
        {
            CharactersByTags = new Dictionary<string, HashSet<CharacterModel>>();
            CharactersByIDs = new Dictionary<string, HashSet<CharacterModel>>();

            foreach (CharacterModel character in this)
            {
                AddCharacterToCategory(character);
                character.RestoreDynamicStats();
            }
        }

        // PORTED_RVA: 0x5e4add8
        protected override void OnItemAdded(CharacterModel character)
        {
            AddCharacterToCategory(character);
        }

        // PORTED_RVA: 0x5e4addc
        protected override void OnItemRemoved(CharacterModel character)
        {
            character.Dispose();
            RemoveCharacterFromCategory(character);
        }

        // PORTED_RVA: 0x5e4ab2c
        private void AddCharacterToCategory(CharacterModel character)
        {
            foreach (string tag in character.AvatarDescription.Tags)
            {
                if (!CharactersByTags.TryGetValue(tag, out HashSet<CharacterModel> byTag))
                {
                    byTag = new HashSet<CharacterModel>();
                    CharactersByTags[tag] = byTag;
                }

                byTag.Add(character);
            }

            string avatarId = character.AvatarDescription.Id;
            if (!CharactersByIDs.TryGetValue(avatarId, out HashSet<CharacterModel> byId))
            {
                byId = new HashSet<CharacterModel>();
                CharactersByIDs[avatarId] = byId;
            }

            byId.Add(character);
        }

        // PORTED_RVA: 0x5e4ae10
        private void RemoveCharacterFromCategory(CharacterModel character)
        {
            foreach (string tag in character.AvatarDescription.Tags)
            {
                if (CharactersByTags.TryGetValue(tag, out HashSet<CharacterModel> byTag))
                {
                    byTag.Remove(character);
                }
            }

            if (CharactersByIDs.TryGetValue(character.AvatarDescription.Id, out HashSet<CharacterModel> byId))
            {
                byId.Remove(character);
            }

            if (character.AvatarDescription.Tags.Contains("horde"))
            {
                IResource hordeModifier = character.Context.Player.Resources["horde_modifier"];
                hordeModifier.SetAmount(Math.Max(hordeModifier.GetAmount() - 1.0, 0.0));
            }
        }

        // PORTED_RVA: 0x5e4b290
        public IEnumerable<CharacterModel> GetTaggedCharacters(string tag)
        {
            if (CharactersByTags.TryGetValue(tag, out HashSet<CharacterModel> set))
            {
                foreach (CharacterModel character in set)
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x5e4b360
        public CharacterModel AddAvatar(string avatarId, Vector3 position, IEntity location, IEntity player, float rotation = 0f, string luid = "")
        {
            CharacterModel character = GenerateAvatar(avatarId, position, location, player, rotation, luid);
            AddItem(character, string.Empty, null);
            CallCreated(character);
            return character;
        }

        internal CharacterModel AddAvatarWithName(string avatarId, Vector3 position, IEntity location, IEntity player, string customName, float rotation = 0f, string luid = "")
        {
            CharacterModel character = GenerateAvatar(avatarId, position, location, player, rotation, luid);
            if (!string.IsNullOrEmpty(customName))
            {
                character.SetName(customName);
            }
            AddItem(character, string.Empty, null);
            CallCreated(character);
            return character;
        }

        // PORTED_RVA: 0x5e4b464
        private CharacterModel GenerateAvatar(string avatarId, Vector3 position, IEntity location, IEntity player, float rotation = 0f, string luid = "")
        {
            global::Client.Models.References.References references = global::Client.Models.References.References.Instance;
            AvatarDescription avatarDescription = references.Avatars[avatarId];
            string uid = GetNewUniqueIndex();
            CharacterModel character = new CharacterModel(uid, avatarDescription, _context.EntityContext, EmptyRaw.Default, false, false);
            AvatarViewDescription avatarView = references.AvatarsView[avatarId];
            string name = !avatarView.IsRandomName
                ? avatarView.Name
                : references.Names[UnityEngine.Random.Range(0, references.Names.Count)];
            double now = _tsNow.Now;
            int prefabIndex = UnityEngine.Random.Range(0, avatarView.PrefabsLocationAddressable.Count);
            character.Init(name, now, prefabIndex, location, player, luid);
            character.SetPosition(position, true, false, true);
            character.SetRotation(new Vector3(0f, rotation, 0f), true);
            return character;
        }

        // PORTED_RVA: 0x5e4b7ac
        private void CallCreated(CharacterModel item)
        {
            Created?.Invoke(this, item);
        }

        // PORTED_RVA: 0x5e4b7d4
        public void AddCreatedAvatar(CharacterModel character, Vector3 position)
        {
            character.SetPosition(position, true, false, true);
            AddItem(character, string.Empty, null);
            CallCreated(character);
        }

        // PORTED_RVA: 0x5e4b8c8
        public bool TryRemoveAvatar(CharacterModel character)
        {
            if (TryGetIndex(character, out string index))
            {
                RemoveItem(index);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5e4b95c
        public bool TryRemoveAllCharactersWithAvatar(string avatarId)
        {
            List<CharacterModel> matching = this.Where(character => character.AvatarDescription.Id == avatarId).ToList();
            bool removed = false;
            foreach (CharacterModel character in matching)
            {
                character.States.Activate("cancel_action");
                removed |= TryRemoveAvatar(character);
            }

            return removed;
        }

        // PORTED_RVA: 0x5e4bc5c
        protected override string GetDescriptionId(CharacterModel item)
        {
            return item.AvatarDescription.Id;
        }

        // PORTED_RVA: 0x5e4bc7c
        public CharacterModel CreateDeadAvatar(string avatarId, Vector3 position, IEntity location, IEntity player)
        {
            CharacterModel character = AddAvatar(avatarId, position, location, player, 0f, string.Empty);
            character.InitPosition();
            character.Stats["health"].SetAmount(0.0);
            return character;
        }

        // PORTED_RVA: 0x5e4be40
        protected override IEither<Unit, CharacterModel> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData)
        {
            if (_context.EntityContext.References.Avatars.TryGetValue(descriptionId, out AvatarDescription avatarDescription))
            {
                return new Right<Unit, CharacterModel>(new CharacterModel(uid, avatarDescription, _context.EntityContext, rawData, false, false));
            }

            return new Left<Unit, CharacterModel>(Unit.unit);
        }

        // PORTED_RVA: 0x5e4bfbc
        protected override string GetItemId(CharacterModel item)
        {
            return item.UId;
        }
    }
}
