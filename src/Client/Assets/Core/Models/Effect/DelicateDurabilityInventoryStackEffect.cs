// PORTED_CLASS: Assets.Core.Models.Effect.DelicateDurabilityInventoryStackEffect
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.Effect
{
    public class DelicateDurabilityInventoryStackEffect : StackEffect
    {
        private readonly DelicateDurabilityStackEffectDescription _delicateEffectDescription;

        // PORTED_RVA: 0x5dee690
        public DelicateDurabilityInventoryStackEffect(IEntity entity, DelicateDurabilityStackEffectDescription effectDescription)
            : base(entity, effectDescription)
        {
            _delicateEffectDescription = effectDescription;
        }

        // PORTED_RVA: 0x5dee76c
        public DelicateDurabilityInventoryStackEffect(IEntity entity, DelicateDurabilityStackEffectDescription effectDescription, IDictionary<string, object> initNode)
            : base(entity, effectDescription, initNode)
        {
            _delicateEffectDescription = effectDescription;
        }

        // PORTED_RVA: 0x5dee850
        protected override void OnStart()
        {
            base.OnStart();
            _character.OnHit += OnHit;
        }

        // PORTED_RVA: 0x5deea2c
        protected override void OnStop()
        {
            base.OnStop();
            _character.OnHit -= OnHit;
        }

        // PORTED_RVA: 0x5deec08
        private void OnHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            if (character.LastHitCharacter == null)
            {
                return;
            }

            int durabilityLoss = (int)(_delicateEffectDescription.DamageModify.Generate(character, character.Context.Arguments) * damage);
            foreach (IInventoryCell cell in GetInventoryCells(character))
            {
                IDurabilityInventoryStack durabilityStack = (IDurabilityInventoryStack)cell.Stack;
                durabilityStack.ChangeDurability(-durabilityLoss);
                if (durabilityStack.Durability <= 0 && durabilityStack.DurabilityStackDescription.Brokeable)
                {
                    cell.Clear();
                }
            }
        }
    }
}
