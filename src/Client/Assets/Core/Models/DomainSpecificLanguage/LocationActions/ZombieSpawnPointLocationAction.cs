// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ZombieSpawnPointLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ZombieSpawnPointLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x45d00ec
        public ZombieSpawnPointLocationAction(
            DelayLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45d0164
        protected override void OnStart()
        {
            Vector3 targetPosition = GetTargetPosition(Target);
            Vector3 direction = (targetPosition - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector(), true);
            Character.States.Deactivate("player_stealth");
            base.OnStart();
        }

        // PORTED_RVA: 0x45d038c
        protected Vector3 GetTargetPosition(ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x45d04d0
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }
    }
}
