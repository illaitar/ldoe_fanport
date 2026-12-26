// PORTED_CLASS: Client.Models.Resources.Behaviour.PassiveDecreaseStatBehaviour
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Resources;

namespace Client.Models.Resources.Behaviour
{
    public sealed class PassiveDecreaseStatBehaviour : StatBehaviour<PassiveDecreaseStatBehaviourDescription>
    {
        private double _lastStatIncreaseTimer;
        private double _tickStartTimer;

        public override bool IsSerializable
        {
            // PORTED_RVA: 0x4a2db30
            get => false;
        }

        // PORTED_RVA: 0x4a2db38
        // PORTED_RVA: 0x4a2db40
        public double Floor { get; set; }

        // PORTED_RVA: 0x4a2db48
        public PassiveDecreaseStatBehaviour(IResource resource, PassiveDecreaseStatBehaviourDescription description, IDictionary<string, object> initNode)
            : base(resource, description)
        {
            resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x4a2dc6c
        private void OnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue >= oldvalue)
            {
                _lastStatIncreaseTimer = 0.0;
            }
        }

        // PORTED_RVA: 0x4a2dc7c
        protected override void OnUpdate(double deltaTime)
        {
            _tickStartTimer += deltaTime;
            _lastStatIncreaseTimer += deltaTime;
            double currentAmount = _resource.GetAmount();
            if (currentAmount <= Floor)
            {
                return;
            }
            if (currentAmount == _description.ActiveThreshold)
            {
                return;
            }
            double prolongDuration = _description.ProlongDuration.Generate(_resource.Entity, _resource.Entity.Context.Arguments);
            if (_lastStatIncreaseTimer < prolongDuration)
            {
                _tickStartTimer = 0.0;
                return;
            }
            double decreasePeriod = _description.DecreasePeriod.Generate(_resource.Entity, _resource.Entity.Context.Arguments);
            if (_tickStartTimer < decreasePeriod)
            {
                return;
            }
            _tickStartTimer = 0.0;
            DecreaseResource(currentAmount);
        }

        // PORTED_RVA: 0x4a2e140
        private void DecreaseResource(double resourceAmount)
        {
            double decreaseAmount = _description.DecreaseAmount.Generate(_resource.Entity, _resource.Entity.Context.Arguments);
            double newAmount = Math.Max(resourceAmount - decreaseAmount, Floor);
            if (newAmount == resourceAmount)
            {
                return;
            }
            _resource.SetAmount(newAmount);
        }

        // PORTED_RVA: 0x4a2e444
        public override void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
