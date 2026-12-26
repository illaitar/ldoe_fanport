// PORTED_CLASS: LocalPackages.Producer.Tasks.OnResourceChangedTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Resources;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public sealed class OnResourceChangedTask : ProducerEventTask<OnResourceChangedTaskDescription>
    {
        private IResource _resource;
        private ResourceAmountHandler _handler;
        private string _resourceId;

        // PORTED_RVA: 0x47a6144
        public OnResourceChangedTask(OnResourceChangedTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x47a61a4
        protected override bool Subscribe()
        {
            _resourceId = Description.ResourceId.Read(Values);
            if (string.IsNullOrEmpty(_resourceId))
            {
                return false;
            }

            IResourceCollection resources = Context?.EntityContext?.Player?.Resources;
            if (resources == null || !resources.TryGetValue(_resourceId, out IResource resource) || resource == null)
            {
                return false;
            }

            _resource = resource;
            ResourceAmountHandler handler = null;
            handler = (changed, oldValue, newValue) => OnAmountChanged(handler, oldValue, newValue);
            _handler = handler;
            _resource.AmountChanged += _handler;
            return true;
        }

        // PORTED_RVA: 0x47a6548
        protected override void Unsubscribe()
        {
            if (_resource == null)
            {
                return;
            }

            _resource.AmountChanged -= _handler;
            _resource = null;
            _handler = null;
        }

        // PORTED_RVA: 0x47a662c
        protected override void OnReset()
        {
            base.OnReset();
            _resourceId = null;
        }

        // PORTED_RVA: 0x47a6684
        private void OnAmountChanged(ResourceAmountHandler handler, double oldValue, double newValue)
        {
            if (_handler != handler || TaskState != ProducerTaskState.Running)
            {
                return;
            }

            int delta = (int)Math.Round(newValue - oldValue, MidpointRounding.AwayFromZero);
            if (delta == 0)
            {
                return;
            }

            if (delta < 0 && Description.Direction == ResourceChangeDirection.Increase)
            {
                return;
            }

            if (delta > 0 && Description.Direction == ResourceChangeDirection.Decrease)
            {
                return;
            }

            Outputs.Set(Description.Id, OnResourceChangedTaskDescription.DeltaOutputPort, delta);
            Outputs.Set(Description.Id, OnResourceChangedTaskDescription.ValueOutputPort, (int)Math.Round(newValue, MidpointRounding.AwayFromZero));
            Fire();
        }

        // PORTED_RVA: 0x47a6954
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running)
            {
                return null;
            }

            return base.GetRuntimeDisplayValue() + ": " + _resourceId;
        }
    }
}
