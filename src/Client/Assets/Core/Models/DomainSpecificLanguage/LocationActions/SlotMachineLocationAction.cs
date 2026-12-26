// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SlotMachineLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class SlotMachineLocationAction : LocationActionBase<SlotMachineLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly BattleContext _context;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45a67c0
            get;
        }

        // PORTED_RVA: 0x45a67c8
        public SlotMachineLocationAction(SlotMachineLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
            Target = target;
        }

        // PORTED_RVA: 0x45a68b4
        protected override void OnInit()
        {
            _character.States.Activate("busy");
            _character.States.Activate("soft_lock");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
            Description.StartReward.Award(_context.Player, null);
        }

        // PORTED_RVA: 0x45a6bbc
        protected override void OnStart()
        {
            Vector3 targetPos = Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPos - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x45a6e24
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45a6e7c
        protected override void Completed()
        {
            base.Completed();
            Description.CompleteReward.Award(_context.Player, null);
            _character.States.Deactivate("busy");
            _character.States.Deactivate("soft_lock");
            _character.States.Activate("default");
        }

        // PORTED_RVA: 0x45a711c
        public void ActionComplete()
        {
            Complete();
        }

        // PORTED_RVA: 0x45a7164
        protected override void Disposed()
        {
        }
    }
}
