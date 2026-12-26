// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CharacterSkin
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Any;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Characters.Skins.Descriptions;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Characters.Skins
{
    public class CharacterSkin : IModel, ISerializableObject
    {
        private readonly EntityContext _context;
        private readonly Player _player;
        private readonly CharacterSkinDescription _description;
        private readonly BoolFlag _flag;
        private readonly ICharacterSkinViewDescription _viewDescription;

        // PORTED_RVA: 0x5e4f86c
        // PORTED_RVA: 0x5e4f91c
        public event Action<CharacterSkin> Changed;

        // PORTED_RVA: 0x5e4f9cc
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5e4f9d4
        public CharacterSkinDescription Description => _description;

        // PORTED_RVA: 0x5e4f9dc
        public ICharacterSkinViewDescription ViewDescription => _viewDescription;

        // PORTED_RVA: 0x5e4f9e4
        public bool IsAvailable
        {
            get
            {
                if (_flag != null && !_flag.IsActive)
                {
                    return false;
                }

                return _description.UnlockRequirement.Check(_player);
            }
        }

        // PORTED_RVA: 0x5e4fab8
        public CharacterSkin(EntityContext context, string skinId)
        {
            _context = context;
            _player = _context.Player;
            _description = _context.References.CharacterSkinDescriptions.Skins[skinId];
            _viewDescription = _context.References.CharacterSkinViewDescriptions[skinId];

            if (!string.IsNullOrEmpty(_description.BoolFlagId))
            {
                _flag = _player.BoolFlags[_description.BoolFlagId];
                _flag.Changed += OnFlagChanged;
            }
        }

        // PORTED_RVA: 0x5e4fca8
        private void OnFlagChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5e4fcc8
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
