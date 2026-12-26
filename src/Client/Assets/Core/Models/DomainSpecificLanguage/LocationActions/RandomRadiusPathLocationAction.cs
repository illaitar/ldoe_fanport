// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RandomRadiusPathLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RandomRadiusPathLocationAction : SetPathLocationAction<RandomRadiusPathLocationActionDescription>
    {
        // PORTED_RVA: 0x4594080
        public RandomRadiusPathLocationAction(
            RandomRadiusPathLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45940f8
        protected override Vector3[] GetPath()
        {
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float randomDistance = Random.Range(0f, Description.Radius);
            Vector3 direction = randomRotation * Vector3.forward;
            Vector3 ownerPos = _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            LocationDescription locationDescription = _context.LocationModel.Description;
            float targetX = ownerPos.x + randomDistance * direction.x;
            float targetZ = ownerPos.z + randomDistance * direction.z;
            if (locationDescription.MinBorderX > 0f)
            {
                targetX = Mathf.Clamp(targetX, locationDescription.MinBorderX, locationDescription.MinBorderX + locationDescription.XRange);
                targetZ = Mathf.Clamp(targetZ, locationDescription.MinBorderZ, locationDescription.MinBorderZ + locationDescription.ZRange);
            }

            return _context.LocationModel.FindPath(new Vector3(ownerPos.x, 0f, ownerPos.z), new Vector3(targetX, 0f, targetZ));
        }
    }
}
