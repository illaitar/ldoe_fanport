// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ArrowLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class ArrowLocationAction : LocationActionBase<ArrowLocationActionDescription>
    {
        private readonly float _speed;
        protected readonly Player _player;
        protected readonly LocationModel _location;
        private bool _init;

        // PORTED_RVA: 0x451d250
        // PORTED_RVA: 0x451d2ec
        public event Action OnTargetReached;

        // PORTED_RVA: 0x451d388
        // PORTED_RVA: 0x451d438
        public event Action<Vector3> OnArrowPositionChanged;

        public Vector3 Position
        {
            // PORTED_RVA: 0x451d210
            get;
            // PORTED_RVA: 0x451d21c
            private set;
        }

        public Vector3 TargetPosition
        {
            // PORTED_RVA: 0x451d228
            get;
            // PORTED_RVA: 0x451d234
            protected set;
        }

        public CharacterModel OwnerCharacterModel
        {
            // PORTED_RVA: 0x451d240
            get;
            // PORTED_RVA: 0x451d248
            private set;
        }

        // PORTED_RVA: 0x451d4e8
        protected ArrowLocationAction(
            ArrowLocationActionDescription description,
            Player player,
            LocationModel location,
            CharacterModel owner,
            ILocationObject target,
            float speed)
            : base(description, player.Context.BattleContext, owner, target)
        {
            _player = player;
            _location = location;
            OwnerCharacterModel = owner;
            _speed = speed;
        }

        // PORTED_RVA: 0x451d5b8
        protected override void OnInit()
        {
            _init = true;
            Position = OwnerCharacterModel.PartPosition.GetValue(Description.ArrowAppearsPartIndex);
        }

        // PORTED_RVA: 0x451d63c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x451d640
        public override void Update(double deltaTime)
        {
            if (!_init)
            {
                return;
            }

            OnUpdate(deltaTime);
            MoveArrow(deltaTime);
            CheckHit();
        }

        protected abstract void OnUpdate(double delta);

        // PORTED_RVA: 0x451d688
        private void MoveArrow(double deltaTime)
        {
            Position = Vector3.MoveTowards(Position, TargetPosition, _speed * (float)deltaTime);
            CallArrowChangedPosition();
        }

        // PORTED_RVA: 0x451d888
        private void CallArrowChangedPosition()
        {
            OnArrowPositionChanged?.Invoke(Position);
        }

        // PORTED_RVA: 0x451d7cc
        private void CheckHit()
        {
            if ((TargetPosition - Position).sqrMagnitude <= 2.25f)
            {
                TargetReached();
                CallArrowTargetReached();
                DeactivateStealth();
                Complete();
            }
        }

        protected abstract void TargetReached();

        // PORTED_RVA: 0x451d8cc
        private void DeactivateStealth()
        {
            if (OwnerCharacterModel.States.ContainsKey("player_stealth"))
            {
                OwnerCharacterModel.States.Deactivate("player_stealth");
            }
        }

        // PORTED_RVA: 0x451d8b0
        private void CallArrowTargetReached()
        {
            OnTargetReached?.Invoke();
        }
    }
}
