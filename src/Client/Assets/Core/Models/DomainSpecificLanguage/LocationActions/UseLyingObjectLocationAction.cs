// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseLyingObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseLyingObjectLocationAction : LocationActionBase<UseLyingObjectLocationActionDescription>
    {
        private double _counter;
        private readonly Arguments.Arguments _arguments;
        private readonly BattleContext _context;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45c6570
            get;
            // PORTED_RVA: 0x45c6578
            private set;
        }

        public LyingObjectModel LyingObject
        {
            // PORTED_RVA: 0x45c6580
            get;
            // PORTED_RVA: 0x45c6588
            private set;
        }

        // PORTED_RVA: 0x45c6590
        public UseLyingObjectLocationAction(UseLyingObjectLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            LyingObject = (LyingObjectModel)target;
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", _context.Player);
            _arguments.Set<global::Assets.Core.Models.Entity.IEntity>("location", _context.LocationModel);
        }

        // PORTED_RVA: 0x45c675c
        protected override void OnInit()
        {
            _counter = 0.0;
            Character.States.Activate("busy");
            Character.States.Activate("soft_lock");
            Character.States.Deactivate("default");
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45c69c8
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45c69cc
        public override void Update(double deltaTime)
        {
            _counter += deltaTime;
            Character.SetDpadSpeed(0f);
            Vector3 direction = LyingObject.Position - Character.Position;
            Character.SetRotation(direction.normalized.RotationVector());
            if (_counter >= Description.Delay)
            {
                if (!Character.WeaponCell.IsEmpty())
                {
                    Character.Inventories.Add(Character.WeaponCell.Stack);
                    Character.WeaponCell.Clear();
                }
                _context.References.Rewards[Description.TakeRewardId].Reward.Award(Character, _arguments);
                string index = _context.LocationModel.LocationObjects.GetIndex(LyingObject);
                _context.LocationModel.LocationObjects.RemoveItem(index);
                Complete();
            }
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45c6f50
        protected override void Completed()
        {
            base.Completed();
            Character.States.Deactivate("busy");
            Character.States.Deactivate("soft_lock");
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x45c7150
        protected override void Disposed()
        {
        }
    }
}
