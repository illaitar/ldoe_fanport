// PORTED_CLASS: Core.Models.LocationActions.ObjectAttack.BuildingAoeInteractor
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Core.Models.LocationActions.ObjectAttack
{
    public class BuildingAoeInteractor
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x570cee8
        public BuildingAoeInteractor(BattleContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x570cf18
        public void Interact(CharacterModel character, Vector3 sourcePosition, float sqrRadius, int damage)
        {
            if (damage <= 0)
            {
                return;
            }

            CharacterModel playerCharacter = _context.Player.Character;
            using (_context.LocationModel.BuilderModel.IterateBuildings().ToListFromPool(out List<IBuilding> buildings))
            {
                foreach (IBuilding building in buildings)
                {
                    if (building.IsBroken)
                    {
                        continue;
                    }

                    Vector3 position = building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
                    if ((position - sourcePosition).sqrMagnitude <= sqrRadius && building.CheckToDamage(character, _context.LocationModel))
                    {
                        bool isPlayer = playerCharacter == character;
                        building.DamageBuilding(_context.Player, _context.LocationModel, damage, isPlayer, isPlayer ? string.Empty : "horde", string.Empty);
                    }
                }
            }
        }
    }
}
