// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseWatchtowerLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseWatchtowerLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _characterModel;
        private readonly IBuildingCollection _collection;
        private readonly IBuilding _building;

        // PORTED_RVA: 0x45ccc74
        public IBuildingCollection Collection => _collection;

        // PORTED_RVA: 0x45ccb3c
        // PORTED_RVA: 0x45ccbd8
        public event Action CollectionFinalize;

        // PORTED_RVA: 0x45ccc7c
        public UseWatchtowerLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _characterModel = (CharacterModel)owner;
            _building = (IBuilding)target;
            _collection = _building.Get<IBuildingCollection>("collection");
        }

        // PORTED_RVA: 0x45cce90
        protected override void OnInit()
        {
            _characterModel.States.Deactivate("default");
            _characterModel.States.Activate("busy");
            Vector3 direction = GetBuldingPosition(_building) - _characterModel.Position;
            _characterModel.SetRotation(direction.normalized.RotationVector());
            _characterModel.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45cd2d4
        private void ReleaseCharacterStates()
        {
            _characterModel.States.Activate("default");
            _characterModel.States.Deactivate("busy");
        }

        // PORTED_RVA: 0x45cd42c
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45cd190
        protected Vector3 GetBuldingPosition(ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x45cd474
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45cd478
        protected override void Completed()
        {
            base.Completed();
            if (_collection.IsCompleted)
            {
                ReleaseCharacterStates();
            }
            else
            {
                CompleteByAction();
            }
        }

        // PORTED_RVA: 0x45cd558
        private void CompleteByAction()
        {
            if (_collection.IsBuilt)
            {
                if (_collection.CheckToComplete(_context.Player))
                {
                    Arguments.Arguments arguments = new Arguments.Arguments();
                    arguments.AddEntity("player", _context.Player);
                    arguments.AddEntity("location", _context.LocationModel);
                    _collection.FinishComplete(_context.Player, arguments);
                    CollectionFinalize?.Invoke();
                    ReleaseCharacterStates();
                    return;
                }
                ReleaseCharacterStates();
                return;
            }
            DelayLocationActionDescription actionDescription = _context.References.LocationActions.Get<DelayLocationActionDescription>("delay_dragbox_watchtower_drop");
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(actionDescription.Type, actionDescription, _context, _characterModel, _building);
            _context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45cd998
        protected override void Disposed()
        {
        }
    }
}
