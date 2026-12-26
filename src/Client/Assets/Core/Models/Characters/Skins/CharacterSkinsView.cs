// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CharacterSkinsView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;

namespace Assets.Core.Models.Characters.Skins
{
    public class CharacterSkinsView
    {
        // PORTED_RVA: 0x5e52570
        public static readonly IDictionary<string, string> PartTypeToCellsTag = new Dictionary<string, string>
        {
            { BodyPartTypes.HEAD, "head" },
            { BodyPartTypes.MASK, "head" },
            { BodyPartTypes.CHEST, "chest" },
            { BodyPartTypes.LEGS, "legs" },
            { BodyPartTypes.BOOTS, "boots" },
            { BodyPartTypes.BACKPACK, "backpack" },
            { BodyPartTypes.QUICK, "quick" },
        };

        public static readonly IDictionary<string, string> CellsTagToPartType = new Dictionary<string, string>
        {
            { "head", BodyPartTypes.HEAD },
            { "chest", BodyPartTypes.CHEST },
            { "legs", BodyPartTypes.LEGS },
            { "boots", BodyPartTypes.BOOTS },
            { "backpack", BodyPartTypes.BACKPACK },
            { "quick", BodyPartTypes.QUICK },
            { "second_quick", BodyPartTypes.QUICK },
        };

        private readonly EntityContext _context;
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x5e51c18
        public IEnumerable<CharacterSkin> EquipedSkins => EquipedSkinsEnum();

        // PORTED_RVA: 0x5e4e018
        public CharacterSkinsView(EntityContext context, CharacterModel characterModel)
        {
            _context = context;
            _characterModel = characterModel;
        }

        // PORTED_RVA: 0x5e51c9c
        public int GetBodyPartId(string partType, bool useCustomPreview = true)
        {
            TagInventoryCell cell = _characterModel.TaggedEquip[PartTypeToCellsTag[partType]];
            string inventoryId = _characterModel.Equip.InventoryParts[cell.InventoryIndex].Id;
            int defaultBodypart = CheckForDefaultBodypart(cell, partType)
                ? _context.References.InventoryViews[inventoryId].Cells[cell.Id].Bodypart
                : _context.References.InventoryStackViews[cell.Stack.Id].Bodypart;
            return GetSkinnedBodyPartId(cell, partType, defaultBodypart, useCustomPreview);
        }

        // PORTED_RVA: 0x5e52014
        private bool CheckForDefaultBodypart(TagInventoryCell cell, string partType)
        {
            if (cell.IsEmpty())
            {
                return true;
            }

            if (cell.Tag != BodyPartTypes.HEAD)
            {
                return false;
            }

            if (_characterModel.Skins.GetCurrentSkin(partType) == null)
            {
                return true;
            }

            InventoryStackView stackView = _context.References.InventoryStackViews[cell.Stack.Id];
            if (partType == BodyPartTypes.MASK && !stackView.IsHeadMask)
            {
                return true;
            }

            if (partType != BodyPartTypes.MASK)
            {
                return stackView.IsHeadMask;
            }

            return false;
        }

        // PORTED_RVA: 0x5e52214
        private int GetSkinnedBodyPartId(TagInventoryCell cell, string partType, int defaultBodypart, bool useCustomPreview)
        {
            CharacterSkin skin = _characterModel.Skins.GetCurrentSkin(partType);
            if (skin == null)
            {
                return defaultBodypart;
            }

            return skin.ViewDescription.GetBodyPart(_characterModel, cell, partType, defaultBodypart, useCustomPreview);
        }

        // PORTED_RVA: 0x5e52324
        public BodyPartMeshModifyData GetBodypartMeshData(string tag)
        {
            TagInventoryCell cell = _characterModel.TaggedEquip[tag];
            return GetSkinnedBodyPartMeshData(tag, cell);
        }

        // PORTED_RVA: 0x5e51c1c
        private IEnumerable<CharacterSkin> EquipedSkinsEnum()
        {
            foreach (KeyValuePair<string, CharacterSkin> pair in _characterModel.Skins.CurrentSkins)
            {
                CharacterSkin skin = _characterModel.Skins.GetSkin(pair.Value.Description.Id);
                if (skin.ViewDescription.IsEquipped(_characterModel, skin.Description.BodyParts.First()))
                {
                    yield return skin;
                }
            }
        }

        // PORTED_RVA: 0x5e52394
        private BodyPartMeshModifyData GetSkinnedBodyPartMeshData(string partType, TagInventoryCell cell)
        {
            if (cell.IsEmpty())
            {
                return BodyPartMeshModifyData.StandardMeshData;
            }

            CharacterSkin skin = _characterModel.Skins.GetCurrentSkin(partType);
            if (skin == null)
            {
                return BodyPartMeshModifyData.StandardMeshData;
            }

            ICharacterSkinViewDescription viewDescription = skin.ViewDescription;
            return new BodyPartMeshModifyData
            {
                Scale = viewDescription.GetScale(cell),
                Pivot = viewDescription.GetPivot(cell),
            };
        }
    }
}
