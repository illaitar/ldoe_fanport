// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.HitProxy.TransportHitProxy
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.ElementalDamageRules.HitProxy
{
    public class TransportHitProxy : IHitProxy
    {
        private readonly TransportModel _transportModel;
        private readonly TransportHitProxyDescription _description;

        // PORTED_RVA: 0x5e2b38c
        public TransportHitProxy(TransportHitProxyDescription description, TransportModel transportModel)
        {
            _transportModel = transportModel;
            _description = description;
        }

        // PORTED_RVA: 0x5e2b3d0
        public bool CheckActive()
        {
            return !_transportModel.IsBroken();
        }

        // PORTED_RVA: 0x5e2b3f8
        public void Hit(
            int damage,
            Vector3 sourcePosition,
            IElementalAttackDescription elementalAttack,
            WeaponDescription weaponDescription,
            int hitState,
            CharacterModel character = null,
            HitSource hitSource = HitSource.None,
            bool critical = false,
            WeaponInventoryStack weaponStack = null,
            string sourceLabel = null)
        {
            if (damage < 1)
            {
                return;
            }
            int transportDamage = Math.Max(1, (int)(_description.DamageMultiplier * damage));
            _transportModel.HitTransport(transportDamage, character, sourceLabel);
        }
    }
}
