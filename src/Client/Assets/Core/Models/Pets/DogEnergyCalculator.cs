// PORTED_CLASS: Assets.Core.Models.Pets.DogEnergyCalculator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Resources;
using Client.Models.References;

namespace Assets.Core.Models.Pets
{
    public class DogEnergyCalculator : BaseCoreController
    {
        private readonly EntityContext _context;
        private readonly CharacterModel _dogCharacter;
        private readonly LimitedResource _dogEnergyResource;
        private readonly IResource _perkBoostResource;
        private IDurabilityInventoryStack _energyStack;
        private double _boost;

        // PORTED_RVA: 0x5cae0e4
        public DogEnergyCalculator(EntityContext context, CharacterModel dogCharacter)
        {
            _context = context;
            _dogCharacter = dogCharacter;
            _dogEnergyResource = _context.Player.Resources.Get<LimitedResource>("dog_energy");
            _perkBoostResource = _context.Player.Resources.Get<IResource>("item_perk_dog_energy_boost_weight");
        }

        // PORTED_RVA: 0x5cae2ec
        protected override void OnActivate()
        {
            _dogCharacter.RestoreDynamicStats();
            (_energyStack, _boost) = GetEnergyEquipStack(_dogCharacter, _context.References);
            double decreaseAmount = GetEnergyDecrease(_energyStack, _boost);
            double energyAmount = IsAtHome()
                ? _dogEnergyResource.Maximum + _boost + GetPerkBoostAmount()
                : _dogEnergyResource.GetAmount();
            SetDogEnergy(_boost, decreaseAmount, energyAmount);

            _dogCharacter.Equip.InventoryChanged += OnInventoryChanged;
            _dogCharacter.Equip.StackAdded += OnStackAdded;
            _dogCharacter.Equip.StackRemoved += OnStackRemoved;
            _perkBoostResource.AmountChanged += OnPerkBoostChanged;
        }

        // PORTED_RVA: 0x5caf118
        protected override void OnDeactivate()
        {
            _dogCharacter.Equip.InventoryChanged -= OnInventoryChanged;
            _dogCharacter.Equip.StackAdded -= OnStackAdded;
            _dogCharacter.Equip.StackRemoved -= OnStackRemoved;
            _perkBoostResource.AmountChanged -= OnPerkBoostChanged;
        }

        // PORTED_RVA: 0x5caf430
        private void OnPerkBoostChanged(IResource resource, double oldValue, double newValue)
        {
            double energyAmount = IsAtHome()
                ? _dogEnergyResource.Maximum + _boost + GetPerkBoostAmount()
                : _dogEnergyResource.GetAmount();
            double decreaseAmount = GetEnergyDecrease(_energyStack, _boost);
            SetDogEnergy(_boost, decreaseAmount, energyAmount);
        }

        // PORTED_RVA: 0x5caf4c0
        private void OnStackRemoved(IInventoryCell arg1, IInventoryStack stack)
        {
            if (_energyStack == stack)
            {
                double decreaseAmount = GetEnergyDecrease(_energyStack, _boost);
                double energyAmount = _dogEnergyResource.GetAmount() - GetEnergyByEquip(_energyStack, _boost);
                SetDogEnergy(_boost, decreaseAmount, energyAmount);
                _energyStack = null;
                _boost = 0.0;
            }
        }

        // PORTED_RVA: 0x5caf68c
        private void OnStackAdded(IInventoryCell arg1, IInventoryStack arg2)
        {
            (IDurabilityInventoryStack stack, double boost) = GetEnergyEquipStack(_dogCharacter, _context.References);
            if (stack == null)
            {
                return;
            }
            OnStackRemoved(arg1, _energyStack);
            _energyStack = stack;
            _boost = boost;
            double energyAmount = IsAtHome()
                ? _dogEnergyResource.Maximum + _boost + GetPerkBoostAmount()
                : _dogEnergyResource.GetAmount() + GetEnergyByEquip(_energyStack, _boost);
            double decreaseAmount = GetEnergyDecrease(_energyStack, _boost);
            SetDogEnergy(_boost, decreaseAmount, energyAmount);
        }

        // PORTED_RVA: 0x5caf79c
        private void OnInventoryChanged(IInventories inventories)
        {
            SetDogEnergy(_boost, GetEnergyDecrease(_energyStack, _boost), _dogEnergyResource.GetAmount());
        }

        // PORTED_RVA: 0x5caefa0
        private bool IsAtHome()
        {
            return _context.Player.GlobalMapMovement.InsideHomeLocation;
        }

        // PORTED_RVA: 0x5caf074
        private void SetDogEnergy(double equipBoostAmount, double decreaseAmount, double energyAmount)
        {
            _dogEnergyResource.BoostAmount = GetPerkBoostAmount() + equipBoostAmount;
            _dogEnergyResource.DecreaseAmount = decreaseAmount;
            _dogEnergyResource.SetAmount(energyAmount);
        }

        // PORTED_RVA: 0x5caefd0
        private double GetPerkBoostAmount()
        {
            return _perkBoostResource.GetAmount();
        }

        // PORTED_RVA: 0x5caf564
        private static double GetEnergyByEquip(IDurabilityInventoryStack energyStack, double dogEnergyMaxBoost)
        {
            return energyStack == null
                ? 0.0
                : (float)energyStack.Durability / energyStack.GetMaximumDurability() * dogEnergyMaxBoost;
        }

        // PORTED_RVA: 0x5caee70
        public static double GetEnergyDecrease(IDurabilityInventoryStack energyStack, double dogEnergyMaxBoost)
        {
            return energyStack == null
                ? 0.0
                : (1f - (float)energyStack.Durability / energyStack.GetMaximumDurability()) * dogEnergyMaxBoost;
        }

        // PORTED_RVA: 0x5cae6d0
        public static ValueTuple<IDurabilityInventoryStack, double> GetEnergyEquipStack(CharacterModel dogCharacter, global::Client.Models.References.References references)
        {
            foreach (IInventoryCell cell in dogCharacter.Equip.Cells.Where(cell => !cell.IsEmpty()))
            {
                if (references.Items.TryGetValue(cell.Stack.Id, out ItemDescription itemDescription)
                    && itemDescription is EquipItemDescription equipItemDescription
                    && equipItemDescription.EquipBehaviour.ExtractEquipBehaviour(out StatesEquipBehaviour statesEquipBehaviour)
                    && statesEquipBehaviour.AddModifiers.TryGetValue("dog_energy_max_boost", out float boost))
                {
                    return (cell.Stack as IDurabilityInventoryStack, boost);
                }
            }
            return (null, 0.0);
        }
    }
}
