// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CatchToNetLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Property;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CatchToNetLocationAction : DelayLocationAction<CatchToNetLocationActionDescription>
    {
        private int _chance;
        private IState _caughtState;
        private IState _releaseState;
        private IState _defeatedState;
        private IInventoryCell _netCell;
        private CharacterModel _catchTarget;
        private readonly IRandomModel _random;

        public bool IsCaught
        {
            // PORTED_RVA: 0x4530cf4
            get;
            // PORTED_RVA: 0x4530cfc
            private set;
        }

        public string StackId
        {
            // PORTED_RVA: 0x4530d04
            get;
            // PORTED_RVA: 0x4530d0c
            private set;
        }

        // PORTED_RVA: 0x4530d14
        public CatchToNetLocationAction(
            CatchToNetLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _random = _context.Player.RandomModels[Description.RandomId];
        }

        // PORTED_RVA: 0x4530dec
        protected override void OnInit()
        {
            base.OnInit();
            Vector3 direction = (_target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
            _catchTarget = _target.GetProperty<NonSerializableProperty<CharacterModel>>("character").Value;
            _caughtState = _catchTarget.States[Description.CaughtStateId];
            _releaseState = _catchTarget.States[Description.ReleaseStateId];
            _defeatedState = _catchTarget.States[Description.DefeatedStateId];
            _netCell = _character.Inventories.GetCellByStackTag(Description.NetStackTag);
            _chance = _netCell.Stack.GetDescription().NetToCatch[_catchTarget.AvatarDescription.SizeType].Chance;
            StackId = _netCell.Stack.Id;
        }

        // PORTED_RVA: 0x45315e4
        protected override void OnStart()
        {
            base.OnStart();
            if (_netCell.IsEmpty())
            {
                Complete();
                return;
            }

            if (_netCell.Stack.GetAmount() > 1)
            {
                _netCell.Stack.ChangeAmount(-1);
            }
            else
            {
                _netCell.Clear();
            }

            _character.OnHit += OnCharacterHit;
            _character.States.Activate("soft_lock");
            _character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x4531ab8
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            Complete();
        }

        // PORTED_RVA: 0x4531b00
        protected override void Completed()
        {
            base.Completed();
            _defeatedState.Deactivate(_catchTarget);
            IsCaught = _random.FromRange(0, 101, true) <= _chance;
            if (!IsCancelled && IsCaught)
            {
                _caughtState.Activate(_catchTarget);
                Arguments.Arguments arguments = new Arguments.Arguments();
                arguments.AddEntity("player", _context.Player);
                arguments.AddEntity("location", _context.LocationModel);
                arguments.AddString("stack_id", StackId);
                _context.References.Rewards[Description.RewardId].Reward.Award(_context.Player, arguments);
            }
            else
            {
                _releaseState.Activate(_catchTarget);
            }

            _character.States.Activate("default");
            _character.States.Deactivate("soft_lock");
        }

        // PORTED_RVA: 0x4532094
        protected override void Disposed()
        {
            base.Disposed();
            if (_character != null)
            {
                _character.OnHit -= OnCharacterHit;
            }
        }
    }
}
