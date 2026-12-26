// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ThroughShotLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ThroughShotLocationActionView : WeaponPerkLocationActionView
    {
        // PORTED_RVA: 0x465616c
        private static readonly int _raycastMask = 0x300;
        private readonly ThroughShotLocationAction _throughShotAction;

        // PORTED_RVA: 0x4655864
        public ThroughShotLocationActionView(GameManager manager, BattleController battleController, ThroughShotLocationAction action)
            : base(manager, battleController, action)
        {
            _throughShotAction = action;
            _throughShotAction.Targets.AddUpdater(CollectTargets);
        }

        // PORTED_RVA: 0x4655948
        private List<CharacterModel> CollectTargets()
        {
            Vector3 origin = Action.Character.Position + Vector3.up;
            ThroughShotLocationActionDescription description = (ThroughShotLocationActionDescription)_throughShotAction.Description;
            float maxDistance = description.ShotLenght;
            if (!Action.HasAnyTarget)
            {
                return new List<CharacterModel>();
            }

            Vector3 direction = (Action.GetTargetPosition() - Action.Character.Position).normalized;
            List<CharacterModel> targets = new List<CharacterModel>();
            RaycastHit[] hits = Physics.RaycastAll(origin, direction, maxDistance, _raycastMask);
            CharacterController[] controllers = new CharacterController[hits.Length];
            float obstacleDistance = float.MaxValue;
            for (int i = 0; i < hits.Length; i++)
            {
                CharacterController controller = hits[i].collider.GetComponent<CharacterController>();
                if (controller == null)
                {
                    float sqrDist = (origin - hits[i].point).sqrMagnitude;
                    if (sqrDist < obstacleDistance)
                    {
                        obstacleDistance = sqrDist;
                    }
                }
                controllers[i] = controller;
            }

            for (int i = 0; i < controllers.Length; i++)
            {
                CharacterController controller = controllers[i];
                if (controller != null && (origin - hits[i].point).sqrMagnitude < obstacleDistance)
                {
                    targets.Add(controller.Model);
                }
            }

            return targets;
        }

        // PORTED_RVA: 0x46560c0
        protected override void OnDispose()
        {
            base.OnDispose();
            _throughShotAction.Targets.RemoveUpdater(CollectTargets);
        }
    }
}
