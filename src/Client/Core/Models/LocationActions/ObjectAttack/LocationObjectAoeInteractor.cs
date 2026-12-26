// PORTED_CLASS: Core.Models.LocationActions.ObjectAttack.LocationObjectAoeInteractor
using System;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Core.Models.LocationActions.ObjectAttack
{
    public class LocationObjectAoeInteractor
    {
        private readonly BattleContext _context;
        private readonly LocationModel _locationModel;

        // PORTED_RVA: 0x570d5c8
        public LocationObjectAoeInteractor(BattleContext context)
        {
            _context = context;
            _locationModel = _context.LocationModel;
        }

        // PORTED_RVA: 0x570dd24
        public void Interact(Vector3 sourcePosition, WeaponDescription weaponDescription, int damage)
        {
            foreach (LocationObjectModel model in _locationModel.LocationObjects)
            {
                ValueTuple<bool, AoeInteractionComponentDescription> aoeResult = GetComponent<AoeInteractionComponentDescription>(model, "aoe_interaction");
                if (!aoeResult.Item1)
                {
                    continue;
                }

                ValueTuple<bool, ObjectHealthComponentDescription> healthResult = GetComponent<ObjectHealthComponentDescription>(model, "object_health");
                if (!healthResult.Item1)
                {
                    continue;
                }

                if (!aoeResult.Item2.WeaponIds.Contains(weaponDescription.Id))
                {
                    continue;
                }

                if ((double)(model.Position - sourcePosition).sqrMagnitude <= aoeResult.Item2.DistanceSqr)
                {
                    if (healthResult.Item2.GetAmount(_locationModel, model) > 0)
                    {
                        healthResult.Item2.Change(_locationModel, model, -damage);
                        model.CallDataChanged();
                    }
                }
            }
        }

        // PORTED_RVA: 0x672f48c
        private ValueTuple<bool, T> GetComponent<T>(LocationObjectModel model, string key)
            where T : ObjectComponentDescription
        {
            if (model.Description.Components.TryGetValue(key, out IObjectComponentDescription component) && component is T typed)
            {
                return (true, typed);
            }

            return (false, null);
        }
    }
}
