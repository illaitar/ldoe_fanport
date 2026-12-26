// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PetLootLocationAction
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PetLootLocationAction : UnlockLootObjectLocationAction
    {
        private BattleContext _battleContext;
        private List<Vector3> _waypoints;
        private PetLootLocationActionDescription _petLootDescription;
        private Arguments.Arguments _arguments;
        private bool _wasCancelled;

        // PORTED_RVA: 0x4584e1c
        public PetLootLocationAction(PetLootLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _petLootDescription = description;
            _battleContext = context;
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("loot", (Models.Entity.IEntity)target);
            _arguments.AddEntity("player", _battleContext.Player);
            _arguments.AddEntity("location", _battleContext.LocationModel);
            List<Transform> waypoints = target.GetProperty<PrimitiveProperty<List<Transform>>>("waypoints").Value;
            _waypoints = new List<Vector3>();
            foreach (Transform waypoint in waypoints)
            {
                _waypoints.Add(waypoint.position);
            }
        }

        // PORTED_RVA: 0x4585248
        protected override void OnStart()
        {
            _character.States.Deactivate("player_stealth");
            for (int i = 0; i < _waypoints.Count; i++)
            {
                _battleContext.LocationModel.AddPointOfInterest(_petLootDescription.PointsName[i], _waypoints[i]);
            }

            _petLootDescription.StartReward.Award(_battleContext.Player, _arguments);
            base.OnStart();
        }

        // PORTED_RVA: 0x4585480
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            if (_elapsedTime >= _unlockDuration)
            {
                if (!_unlockModel.IsUnlocked)
                {
                    _unlockModel.Unlock(_battleContext.LocationModel, _arguments);
                }

                Complete();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4585558
        protected override void OnCancelled(IState state)
        {
            _wasCancelled = true;
            _petLootDescription.CancelReward.Award(_battleContext.Player, _arguments);
            Complete();
        }

        // PORTED_RVA: 0x4585640
        protected override void Completed()
        {
            base.Completed();
            if (_wasCancelled)
            {
                return;
            }

            _petLootDescription.CompleteReward.Award(_battleContext.Player, _arguments);
        }
    }
}
