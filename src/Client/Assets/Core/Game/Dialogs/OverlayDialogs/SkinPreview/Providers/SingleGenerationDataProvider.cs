// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SingleGenerationDataProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Character;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers
{
    public class SingleGenerationDataProvider : IGenerationDataProvider
    {
        private readonly CharacterModel _characterModel;
        private readonly References _references;
        private readonly PlayerSkinDataProvider _skinDataProvider;

        // PORTED_RVA: 0x4f314f4
        public int Gender => _skinDataProvider.Gender;

        // PORTED_RVA: 0x4f31508
        public int SkinColor => _skinDataProvider.SkinColor;

        // PORTED_RVA: 0x4f3151c
        public int HaircutColor => _skinDataProvider.HaircutColor;

        // PORTED_RVA: 0x4f31530
        public int Haircut => _skinDataProvider.Haircut;

        // PORTED_RVA: 0x4f31544
        public int Beard => _skinDataProvider.Beard;

        // PORTED_RVA: 0x4f317fc
        public CharacterGenerationMeshData Head
        {
            get
            {
                _characterModel.Skins.GetCurrentSkin(BodyPartTypes.HEAD).ViewDescription.GetBodyPartPreview(
                    _skinDataProvider.Gender,
                    BodyPartTypes.HEAD,
                    -1,
                    true);
                return new CharacterGenerationMeshData(-1, 1f, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4f319b4
        public CharacterGenerationMeshData Mask
        {
            get
            {
                _characterModel.Skins.GetCurrentSkin(BodyPartTypes.MASK).ViewDescription.GetBodyPartPreview(
                    _skinDataProvider.Gender,
                    BodyPartTypes.MASK,
                    -1,
                    true);
                return new CharacterGenerationMeshData(-1, 1f, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4f31b6c
        public CharacterGenerationMeshData Chest
        {
            get
            {
                var partIndex = _characterModel.Skins.GetCurrentSkin(BodyPartTypes.LEGS).ViewDescription.GetBodyPartPreview(
                    _skinDataProvider.Gender,
                    BodyPartTypes.CHEST,
                    0,
                    true);
                return new CharacterGenerationMeshData(partIndex, 1f, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4f31d28
        public CharacterGenerationMeshData Legs
        {
            get
            {
                var partIndex = _characterModel.Skins.GetCurrentSkin(BodyPartTypes.LEGS).ViewDescription.GetBodyPartPreview(
                    _skinDataProvider.Gender,
                    BodyPartTypes.LEGS,
                    0,
                    true);
                return new CharacterGenerationMeshData(partIndex, 1f, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4f31ee4
        public CharacterGenerationMeshData Feet
        {
            get
            {
                _characterModel.Skins.GetCurrentSkin(BodyPartTypes.BOOTS).ViewDescription.GetBodyPartPreview(
                    _skinDataProvider.Gender,
                    BodyPartTypes.BOOTS,
                    -1,
                    true);
                return new CharacterGenerationMeshData(0, 1f, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4f3209c
        public CharacterGenerationMeshData Backpack
        {
            get
            {
                var cell = _characterModel.TaggedEquip[BodyPartTypes.BACKPACK];
                var inventoryId = _characterModel.Equip.InventoryParts[cell.InventoryIndex].Id;
                var partIndex = !cell.IsEmpty()
                    ? _references.InventoryStackViews[cell.Stack.Id].Bodypart
                    : _references.InventoryViews[inventoryId].Cells[cell.Id].Bodypart;
                return new CharacterGenerationMeshData(partIndex, 1f, Vector3.zero);
            }
        }

        // PORTED_RVA: 0x4f2d1cc
        public SingleGenerationDataProvider(CharacterModel characterModel, References references)
        {
            _characterModel = characterModel;
            _references = references;
            _skinDataProvider = new PlayerSkinDataProvider(characterModel, references);
        }

        // PORTED_RVA: 0x4f31558
        public CharacterGenerationData Build()
        {
            return new CharacterGenerationData(
                Gender,
                SkinColor,
                HaircutColor,
                Haircut,
                Beard,
                new[]
                {
                    Head,
                    Mask,
                    Chest,
                    Legs,
                    Feet,
                    Backpack
                },
                true);
        }
    }
}
