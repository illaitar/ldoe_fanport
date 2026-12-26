// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.EquipDynamicResourceModifiersExtractor
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class EquipDynamicResourceModifiersExtractor : IDynamicResourceModifiersExtractor
    {
        private readonly Player _player;
        private readonly References _references;
        private readonly CharacterModel _characterModel;

        // PORTED_RVA: 0x5c3ab6c
        public EquipDynamicResourceModifiersExtractor(Player player, References references, CharacterModel characterModel)
        {
            _player = player;
            _references = references;
            _characterModel = characterModel;
        }

        // PORTED_RVA: 0x5c3abcc
        public IEnumerable<DynamicResourceModifier> Extract(string dynamicResourceId)
        {
            foreach (EquipInventoryCell equipCell in _characterModel.Equip.Cells.OfType<EquipInventoryCell>())
            {
                if (TryGetModifierFromItems(dynamicResourceId, equipCell, out DynamicResourceModifier itemModifier))
                {
                    yield return itemModifier;
                }

                if (TryGetModifiersFromWeapons(dynamicResourceId, equipCell, out DynamicResourceModifier weaponModifier))
                {
                    yield return weaponModifier;
                }
            }
        }

        // PORTED_RVA: 0x5c3ac9c
        private bool TryGetModifierFromItems(string dynamicResourceId, IInventoryCell equipCell, out DynamicResourceModifier modifier)
        {
            modifier = default;
            if (equipCell.IsEmpty())
            {
                return false;
            }

            if (_references.Items.TryGetValue(equipCell.Stack.Id, out ItemDescription itemDescription)
                && itemDescription is EquipItemDescription equipItemDescription
                && equipItemDescription.EquipBehaviour.ExtractEquipBehaviour(out StatesEquipBehaviour statesEquipBehaviour))
            {
                if (statesEquipBehaviour.AddModifiers.TryGetValue(dynamicResourceId, out float addValue))
                {
                    modifier = new DynamicResourceModifier(DynamicResourceModifier.Type.Additive, addValue);
                    return true;
                }

                if (statesEquipBehaviour.MultiplyModifiers.TryGetValue(dynamicResourceId, out float multValue))
                {
                    modifier = new DynamicResourceModifier(DynamicResourceModifier.Type.Multiplicative, multValue);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5c3b024
        private bool TryGetModifiersFromWeapons(string dynamicResourceId, IInventoryCell equipCell, out DynamicResourceModifier modifier)
        {
            modifier = default;
            if (!equipCell.IsEmpty() && equipCell.Stack is WeaponInventoryStack weaponStack)
            {
                foreach ((string resourceId, DynamicResourceModifier mod) in weaponStack.GetCharacterWeaponStatModifiers(_player, _references))
                {
                    if (dynamicResourceId == resourceId)
                    {
                        modifier = mod;
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
