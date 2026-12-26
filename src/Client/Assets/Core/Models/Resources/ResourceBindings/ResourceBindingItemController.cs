// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingItemController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingItemController : UpdatedBaseCoreController
    {
        private readonly EntityContext _context;
        private readonly BindingDescription _description;
        private readonly IResourceBindingsSyncSource _sourceResource;
        private readonly IResource _targetResource;
        private Queue<Action> _actionsAccumulator = new Queue<Action>();
        private Queue<Action> _actionsToExecute = new Queue<Action>();

        // PORTED_RVA: 0x5c35a70
        public ResourceBindingItemController(EntityContext context, BindingDescription description)
        {
            _context = context;
            _description = description;
            _sourceResource = FactoryManager.Factory.Build<IResourceBindingsSyncSource>(description.SourceResource.Type, context, description.SourceResource);
            _targetResource = context.Player.Resources[description.TargetResource];
        }

        // PORTED_RVA: 0x5c35da4
        protected override void OnUpdate(double deltaTime)
        {
            (_actionsAccumulator, _actionsToExecute) = (_actionsToExecute, _actionsAccumulator);
            _actionsAccumulator.Clear();
            while (_actionsToExecute.Count > 0)
            {
                _actionsToExecute.Dequeue().Invoke();
            }
        }

        // PORTED_RVA: 0x5c35e7c
        protected override void OnActivate()
        {
            UpdateTargetResource(_sourceResource.SourceValue);
            _sourceResource.Attach();
            _sourceResource.SourceChanged += OnSourceChanged;
        }

        // PORTED_RVA: 0x5c36468
        protected override void OnDeactivate()
        {
            _sourceResource.SourceChanged -= OnSourceChanged;
            _sourceResource.Detach();
        }

        // PORTED_RVA: 0x5c365c0
        private void OnSourceChanged()
        {
            _actionsAccumulator.Enqueue(() => UpdateTargetResource(_sourceResource.SourceValue));
        }

        // PORTED_RVA: 0x5c3603c
        private void UpdateTargetResource(double newSourceAmount)
        {
            if (!_description.UpdateTargetResourceRequirement.Check(_context.Player, _context.Arguments))
            {
                return;
            }

            double oldAmount = _targetResource.GetAmount();
            _targetResource.SetAmount(newSourceAmount);
            _description.Reward.Award(_context.Player, _context.Arguments);
            double newAmount = _targetResource.GetAmount();
            if (newAmount > oldAmount)
            {
                _description.IncreaseReward.Award(_context.Player, _context.Arguments);
            }
            else if (newAmount < oldAmount)
            {
                _description.DecreaseReward.Award(_context.Player, _context.Arguments);
            }
        }
    }
}
