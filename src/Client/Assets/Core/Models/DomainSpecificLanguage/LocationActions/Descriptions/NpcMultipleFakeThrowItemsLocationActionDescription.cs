// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.NpcMultipleFakeThrowItemsLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Client.Models.Filters.Characters;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class NpcMultipleFakeThrowItemsLocationActionDescription : NpcMultipleThrowItemsLocationActionDescription
    {
        public bool DamageForEachProjectile
        {
            // PORTED_RVA: 0x45df22c
            get;
        }

        public ICharacterFilter DamageAvatarsFilter
        {
            // PORTED_RVA: 0x45df234
            get;
        }

        public float DamageRadius
        {
            // PORTED_RVA: 0x45df23c
            get;
        }

        public float SqrDamageRadius
        {
            // PORTED_RVA: 0x45df244
            get;
        }

        public float ThrowDelay
        {
            // PORTED_RVA: 0x45df24c
            get;
        }

        public bool RotateToTarget
        {
            // PORTED_RVA: 0x45df254
            get;
        }

        public IAmount ShiftX
        {
            // PORTED_RVA: 0x45df25c
            get;
        }

        public IAmount ShiftZ
        {
            // PORTED_RVA: 0x45df264
            get;
        }

        // PORTED_RVA: 0x45df26c
        public NpcMultipleFakeThrowItemsLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DamageForEachProjectile = descrNode.GetBool("damage_for_each_projectile");
            DamageAvatarsFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("damage_avatars_filter"));
            float radius = descrNode.GetFloat("radius");
            float damageRadius = descrNode.GetFloat("damage_radius", radius);
            DamageRadius = damageRadius;
            SqrDamageRadius = damageRadius * damageRadius;
            ThrowDelay = descrNode.GetFloat("throw_delay");
            RotateToTarget = descrNode.GetBool("rotate_to_target");
            ShiftX = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_x", 0));
            ShiftZ = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_z", 0));
        }
    }
}
