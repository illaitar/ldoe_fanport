// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SyncGenerationDataProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.InventoryBodyPartProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SchemeProviders;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers.SkinProviders;
using Assets.Core.Models.Sync.Skins;
using Client.Models.References;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview.Providers
{
    public class SyncGenerationDataProvider : IGenerationDataProvider
    {
        private readonly ISchemeProvider _schemeProvider;
        private readonly ISkinProvider _skinProvider;
        private readonly IInventoryBodyPartProvider _inventoryProvider;
        private readonly References _references;

        // PORTED_RVA: 0x4f3330c
        public int Gender => (int)_references.SyncSkinSchemeViewDescriptions[_schemeProvider.Scheme.Id].Gender;

        // PORTED_RVA: 0x4f33460
        public int SkinColor => GetAppearanceSkinValue("skin_color");

        // PORTED_RVA: 0x4f334a8
        public int HaircutColor => GetAppearanceSkinValue("hair_color");

        // PORTED_RVA: 0x4f334f0
        public int Haircut => GetAppearanceSkinValue("haircut");

        // PORTED_RVA: 0x4f33538
        public int Beard => GetAppearanceSkinValue("beard");

        // PORTED_RVA: 0x4f33580
        public CharacterGenerationMeshData Head => GetBodyPartSkinValue("head", "head");

        // PORTED_RVA: 0x4f335cc
        public CharacterGenerationMeshData Mask => new CharacterGenerationMeshData(-1, 1f, Vector3.zero);

        // PORTED_RVA: 0x4f3367c
        public CharacterGenerationMeshData Chest => GetBodyPartSkinValue("chest", "chest");

        // PORTED_RVA: 0x4f336c8
        public CharacterGenerationMeshData Legs => GetBodyPartSkinValue("legs", "legs");

        // PORTED_RVA: 0x4f33714
        public CharacterGenerationMeshData Feet => GetBodyPartSkinValue("feet", "feet");

        // PORTED_RVA: 0x4f33760
        public CharacterGenerationMeshData Backpack => GetBodyPartSkinValue("backpack", "backpack");

        // PORTED_RVA: 0x4f2d158
        public SyncGenerationDataProvider(ISchemeProvider schemeProvider, ISkinProvider skinProvider, IInventoryBodyPartProvider inventoryProvider, References references)
        {
            _schemeProvider = schemeProvider;
            _skinProvider = skinProvider;
            _inventoryProvider = inventoryProvider;
            _references = references;
        }

        // PORTED_RVA: 0x4f323f4
        private int GetAppearanceSkinValue(string groupId)
        {
            var scheme = _schemeProvider.Scheme;
            var skinGroup = scheme.Groups[groupId];
            var skin = _skinProvider.GetSkin(skinGroup);
            var schemeView = _references.SyncSkinSchemeViewDescriptions[scheme.Id];
            return schemeView.GetGroup(groupId).GetSkinPartIndex(skin.Id);
        }

        // PORTED_RVA: 0x4f32734
        private CharacterGenerationMeshData GetBodyPartSkinValue(string slotId, string bodyPartId)
        {
            var replaceablePart = _inventoryProvider.GetBodyPart(slotId, bodyPartId);
            var result = new CharacterGenerationMeshData(replaceablePart, 1f, Vector3.zero);
            var scheme = _schemeProvider.Scheme;

            foreach (var (skinGroup, skin) in _skinProvider)
            {
                if (skin != null)
                {
                    var skinView = _references.SyncCharacterSkinGroupViewDescriptions[skinGroup.Id].GetSkin(skin.Id);
                    var schemeView = skinView.GetScheme(scheme.Id);
                    if (schemeView.Contains(bodyPartId))
                    {
                        var bodyParts = schemeView[bodyPartId];
                        SyncCharacterSkinBodyPartViewDescription partView = null;
                        if (bodyParts.Contains(replaceablePart))
                        {
                            partView = bodyParts[replaceablePart];
                        }
                        else if (bodyParts.Default != null)
                        {
                            partView = bodyParts.Default;
                        }

                        if (partView != null)
                        {
                            result = new CharacterGenerationMeshData(partView.SkinPart, partView.Scale, partView.Pivot);
                        }
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4f33090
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
