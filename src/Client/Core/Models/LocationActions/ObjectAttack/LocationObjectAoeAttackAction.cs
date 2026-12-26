// PORTED_CLASS: Core.Models.LocationActions.ObjectAttack.LocationObjectAoeAttackAction
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ObjectAttack;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Core.Models.LocationActions.ObjectAttack
{
    public abstract class LocationObjectAoeAttackAction : LocationObjectAttackAction<LocationObjectAttackActionDescription>
    {
        protected LocationObjectAoeInteractor LocationObjectAoeInteractor;

        // PORTED_RVA: 0x570d510
        protected LocationObjectAoeAttackAction(
            LocationObjectAttackActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target) : base(description, context, owner, target)
        {
            LocationObjectAoeInteractor = new LocationObjectAoeInteractor(context);
        }

        // PORTED_RVA: 0x570d618
        protected override bool HasTarget()
        {
            return true;
        }

        // PORTED_RVA: 0x570d620
        private bool CheckDistance(Vector3 characterPosition, Vector3 sourcePosition, float sqrRadius)
        {
            return (characterPosition - sourcePosition).sqrMagnitude <= sqrRadius;
        }

        // PORTED_RVA: 0x570d64c
        protected override void HitBehaviour(Vector3 sourcePosition, bool critical)
        {
            HitEnemies(sourcePosition);
            if (Description.DestroyResourceObjects)
            {
                HitResourceObjects(sourcePosition);
            }

            LocationObjectAoeInteractor.Interact(sourcePosition, _weaponDescription, 1);
        }

        // PORTED_RVA: 0x570d898
        private void HitResourceObjects(Vector3 sourcePosition)
        {
            float radius = _weaponDescription.GetStat("radius", _context.Player);
            float sqrRadius = radius * radius;
            foreach (ResourceObjectModel resource in _context.LocationModel.ResourceObjects)
            {
                if (Description.CheckResource(resource.Description.Id) && CheckDistance(resource.Position, sourcePosition, sqrRadius))
                {
                    int damage = (int)_context.References.WeaponStatAmounts["damage"].Generate(_context.Player, _weaponDescription, null);
                    resource.Amount = -damage;
                }
            }
        }

        // PORTED_RVA: 0x570d6f8
        private void HitEnemies(Vector3 sourcePosition)
        {
            foreach (CharacterModel target in FindEnemies(sourcePosition))
            {
                HitTargetBehaviour(target, sourcePosition, HasCriticalForCurrentTarget(target));
            }
        }

        // PORTED_RVA: 0x570e15c
        private bool HasCriticalForCurrentTarget(CharacterModel target)
        {
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", _context.Player);
            return _weaponDescription.CriticalCharacterRequirement.Check(_ownerCharacterModel, arguments)
                && _weaponDescription.CriticalTargetRequirement.Check(target, arguments);
        }

        protected abstract List<CharacterModel> FindEnemies(Vector3 sourcePosition);

        // PORTED_RVA: 0x570e30c
        protected bool CheckTarget(CharacterModel character, Vector3 point, float sqrRadius)
        {
            return CheckAlive(character)
                && CheckDistance(character.Position, point, sqrRadius)
                && !CheckWalls(character.Position, point);
        }

        // PORTED_RVA: 0x570e408
        private bool CheckAlive(CharacterModel character)
        {
            return !character.IsDead;
        }
    }
}
