// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GrenadeFishShockCollisionLocationAction
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GrenadeFishShockCollisionLocationAction : LocationActionBase<GrenadeFishShockCollisionLocationActionDescription>
    {
        private readonly ILocationObject _locationObject;
        private readonly BattleContext _context;
        private double _elapsedTime;

        // PORTED_RVA: 0x4561a30
        // PORTED_RVA: 0x4561acc
        public event Action OnDelayCompleted;

        public Vector3 Position
        {
            // PORTED_RVA: 0x4561b68
            get;
        }

        // PORTED_RVA: 0x4561b74
        public GrenadeFishShockCollisionLocationAction(GrenadeFishShockCollisionLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _locationObject = owner;
            Position = owner.GetProperty<Vector3Property>("position").Value;
        }

        // PORTED_RVA: 0x4561cd4
        protected override void OnInit()
        {
            _elapsedTime = 0.0;
        }

        // PORTED_RVA: 0x4561cdc
        protected override void OnStart()
        {
            _locationObject.GetProperty<BoolProperty>("drown").Value = true;
        }

        // PORTED_RVA: 0x4561dc4
        public override void Update(double deltaTime)
        {
            if (_elapsedTime >= Description.Delay)
            {
                OnDelayComplete();
            }

            _elapsedTime += deltaTime;
        }

        // PORTED_RVA: 0x4561e3c
        private void OnDelayComplete()
        {
            CallOnDelayCompleted();
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("location", _context.LocationModel);
            args.AddObject("location_object", _locationObject);
            _context.References.Rewards[Description.Reward].Reward.Award(_context.LocationModel, args);
            Complete();
        }

        // PORTED_RVA: 0x4562078
        private void CallOnDelayCompleted()
        {
            OnDelayCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4562094
        protected override void Disposed()
        {
        }
    }
}
