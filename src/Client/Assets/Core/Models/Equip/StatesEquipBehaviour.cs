// PORTED_CLASS: Assets.Core.Models.Equip.StatesEquipBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.States;
using Extensions;

namespace Assets.Core.Models.Equip
{
    public class StatesEquipBehaviour : EquipBehaviour
    {
        private readonly List<string> _activateStates;
        private readonly List<string> _deactivateStates;
        private readonly string _resourceCollectionId;
        private readonly string _statesCollectionId;
        private readonly bool _needApplyStates;
        private readonly bool _needApplyModifiers;

        public IDictionary<string, float> AddModifiers { get; }
        public IDictionary<string, float> MultiplyModifiers { get; }

        // PORTED_RVA: 0x5ddaabc
        public StatesEquipBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            AddModifiers = descrNode.GetDictionaryStringFloat("add_modifiers");
            MultiplyModifiers = descrNode.GetDictionaryStringFloat("multiply_modifiers");
            _needApplyModifiers = AddModifiers.Count + MultiplyModifiers.Count > 0;
            _resourceCollectionId = descrNode.GetString("resource_collection_id", "stats");
            _activateStates = descrNode.GetStringList("activate_states");
            _deactivateStates = descrNode.GetStringList("deactivate_states");
            _needApplyStates = _activateStates.Count + _deactivateStates.Count > 0;
            _statesCollectionId = descrNode.GetString("states_collection_id", "states");
        }

        // PORTED_RVA: 0x5ddada4
        public override void Weared(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            AddStates(entity);
            AddResourcesModifiers(entity);
        }

        // PORTED_RVA: 0x5ddbc20
        public override void Removed(IEntity entity, IInventoryStack stack, IInventoryCell cell)
        {
            RemoveStates(entity);
            RemoveResourcesModifiers(entity);
        }

        // PORTED_RVA: 0x5ddc97c
        public override void Changed(IEntity entity, IInventoryStack stack)
        {
        }

        // PORTED_RVA: 0x5ddadcc
        private void AddStates(IEntity entity)
        {
            if (!_needApplyStates)
            {
                return;
            }

            IStates states = entity.Get<IStates>(_statesCollectionId);
            foreach (string state in _deactivateStates)
            {
                states.Deactivate(state);
            }

            foreach (string state in _activateStates)
            {
                states.Activate(state);
            }
        }

        // PORTED_RVA: 0x5ddbc48
        private void RemoveStates(IEntity entity)
        {
            if (!_needApplyStates)
            {
                return;
            }

            IStates states = entity.Get<IStates>(_statesCollectionId);
            foreach (string state in _activateStates)
            {
                states.Deactivate(state);
            }
        }

        // PORTED_RVA: 0x5ddb134
        private void AddResourcesModifiers(IEntity entity)
        {
            if (!_needApplyModifiers)
            {
                return;
            }

            IResourceCollection resources = entity.Get<IResourceCollection>(_resourceCollectionId);
            foreach (KeyValuePair<string, float> pair in AddModifiers)
            {
                if (resources[pair.Key] is DynamicResource dynamicResource)
                {
                    dynamicResource.AddModifier(new DynamicResourceModifier(DynamicResourceModifier.Type.Additive, pair.Value));
                }
                else
                {
                    resources[pair.Key].SetAmount(resources[pair.Key].GetAmount() + pair.Value);
                }
            }

            foreach (KeyValuePair<string, float> pair in MultiplyModifiers)
            {
                if (resources[pair.Key] is DynamicResource dynamicResource)
                {
                    dynamicResource.AddModifier(new DynamicResourceModifier(DynamicResourceModifier.Type.Multiplicative, pair.Value));
                }
                else
                {
                    resources[pair.Key].SetAmount(resources[pair.Key].GetAmount() * pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x5ddbe90
        private void RemoveResourcesModifiers(IEntity entity)
        {
            if (!_needApplyModifiers)
            {
                return;
            }

            IResourceCollection resources = entity.Get<IResourceCollection>(_resourceCollectionId);
            foreach (KeyValuePair<string, float> pair in AddModifiers)
            {
                if (resources[pair.Key] is DynamicResource dynamicResource)
                {
                    dynamicResource.RemoveModifier(new DynamicResourceModifier(DynamicResourceModifier.Type.Additive, pair.Value));
                }
                else
                {
                    resources[pair.Key].SetAmount(resources[pair.Key].GetAmount() - pair.Value);
                }
            }

            foreach (KeyValuePair<string, float> pair in MultiplyModifiers)
            {
                if (resources[pair.Key] is DynamicResource dynamicResource)
                {
                    dynamicResource.RemoveModifier(new DynamicResourceModifier(DynamicResourceModifier.Type.Multiplicative, pair.Value));
                }
                else
                {
                    resources[pair.Key].SetAmount(resources[pair.Key].GetAmount() / pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x5ddc980
        public override bool CheckRemove(IEntity entity, IInventoryStack stack, IInventoryCell other)
        {
            return true;
        }
    }
}
