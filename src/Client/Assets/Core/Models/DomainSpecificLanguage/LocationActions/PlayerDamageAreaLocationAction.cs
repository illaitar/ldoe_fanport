// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayerDamageAreaLocationAction
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class PlayerDamageAreaLocationAction : TickLocationAction<PlayerDamageAreaLocationActionDescription>
    {
        private readonly Player _player;
        private readonly Arguments.Arguments _arguments;

        public CharacterModel Owner
        {
            // PORTED_RVA: 0x45890c0
            get;
        }

        // PORTED_RVA: 0x45890c8
        public PlayerDamageAreaLocationAction(PlayerDamageAreaLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Owner = (CharacterModel)owner;
            _player = context.Player;
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("location", _player.Context.Location);
            _arguments.Set("character", (Models.Entity.IEntity)Owner);
        }

        // PORTED_RVA: 0x458928c
        protected override void Tick()
        {
            HitBehaviour();
        }

        // PORTED_RVA: 0x45895fc
        protected override bool CheckComplete()
        {
            return _elapsedTime > Description.Time;
        }

        // PORTED_RVA: 0x4589290
        private void HitBehaviour()
        {
            foreach (CharacterModel target in Description.TargetRewardFilter.GetFilteredOutCharacters(GetTargetsForHit()))
            {
                if (CheckEquip(target))
                {
                    HitEquip(target);
                }
                else
                {
                    HitTarget(target);
                }
            }
        }

        // PORTED_RVA: 0x4589e7c
        private void HitEquip(CharacterModel character)
        {
            IInventoryCell cell = character.Equip.InventoryParts[Description.PartId].Cells[Description.CellId];
            if (cell.IsEmpty())
            {
                return;
            }

            if (!(cell.Stack is IDurabilityInventoryStack durabilityStack))
            {
                return;
            }

            durabilityStack.ChangeDurability(-Description.EquipReceiveDamage);
            if (durabilityStack.Durability <= 0)
            {
                character.Equip.RemoveStack(durabilityStack);
            }
        }

        // PORTED_RVA: 0x458a36c
        private bool CheckTarget(CharacterModel character)
        {
            return Owner != character && !character.IsDead && CheckAreaIntersect(character);
        }

        // PORTED_RVA: 0x458a3cc
        private bool CheckAreaIntersect(CharacterModel character)
        {
            if (Description.Angle == 0)
            {
                return CheckDistance(character);
            }

            return CheckAngle(character);
        }

        // PORTED_RVA: 0x458a438
        private bool CheckDistance(CharacterModel character)
        {
            return (Owner.Position - character.Position).sqrMagnitude <= Description.Distance;
        }

        // PORTED_RVA: 0x458a4f8
        private bool CheckAngle(CharacterModel target)
        {
            Vector3 forward = Quaternion.Euler(Owner.Rotation) * Vector3.forward;
            Vector3 toTarget = target.Position - Owner.Position;
            return Mathf.Abs(Vector3.Angle(forward, toTarget)) <= Description.Angle * 0.5f;
        }

        // PORTED_RVA: 0x45896d4
        private bool CheckEquip(CharacterModel character)
        {
            if (character.Equip.InventoryParts.Count <= Description.PartId)
            {
                return false;
            }

            if (character.Equip.InventoryParts[Description.PartId].Cells.Count <= Description.CellId)
            {
                return false;
            }

            IInventoryCell cell = character.Equip.InventoryParts[Description.PartId].Cells[Description.CellId];
            if (cell.IsEmpty())
            {
                return false;
            }

            return Description.SaveEquips.Contains(cell.Stack.Id);
        }

        // PORTED_RVA: 0x4589654
        private IEnumerable<CharacterModel> GetTargetsForHit()
        {
            if (CheckTarget(_player.Character))
            {
                yield return _player.Character;
            }

            if (!Description.AllCharacter)
            {
                yield break;
            }

            foreach (CharacterModel character in _player.Context.Location.Characters)
            {
                if (CheckTarget(character))
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x4589b98
        private void HitTarget(CharacterModel target)
        {
            int damage = (int)Description.Damage.Generate(_player);
            _arguments.Set("target", target);
            _arguments.Set("damage", damage);
            HitSource hitSource = Owner.AvatarDescription.Id == "player" ? HitSource.Player : HitSource.Enemy;
            string sourceLabel = Owner.AvatarDescription?.Id;
            int realDamage = target.Hit(damage, target.Position, Owner.ElementalAttack, null, 0, null, hitSource, false, null, sourceLabel);
            _arguments.Set("real_damage", realDamage);
        }
    }
}
