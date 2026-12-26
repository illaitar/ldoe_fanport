// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.ExpiringByRequirementInventoryStackBehaviour
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class ExpiringByRequirementInventoryStackBehaviour : InventoryStackBehaviourDescription<IInventoryStack>
    {
        private IRequirement _expiringRequirement;
        private IRequirementObserver _requirementObserver;
        private readonly string _requirement;
        private bool _isExpired;

        // PORTED_RVA: 0x5dac01c
        public ExpiringByRequirementInventoryStackBehaviour(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _requirement = descrNode.GetString("requirement", "");
        }

        // PORTED_RVA: 0x5dac0d0
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            _isExpired = false;
            _expiringRequirement = entity.Context.References.Requirements[_requirement].Requirement;
            _requirementObserver = FactoryManager.Instance.Build<IRequirementObserver>(_expiringRequirement.Type, entity.Context.Player, _expiringRequirement);
            _requirementObserver.Completed += ExpireStack;
            _requirementObserver.Attach();
            if (_expiringRequirement.Check(entity.Context.Player, null))
            {
                _isExpired = true;
            }
        }

        // PORTED_RVA: 0x5dac654
        private void ExpireStack(IRequirementObserver observer)
        {
            _isExpired = true;
        }

        // PORTED_RVA: 0x5dac660
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
            _requirementObserver.Detach();
            _requirementObserver.Completed -= ExpireStack;
        }

        // PORTED_RVA: 0x5dac7b8
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IInventoryStack stack, double deltaTime)
        {
            if (_isExpired)
            {
                inventoryCell.Clear();
            }
        }
    }
}
