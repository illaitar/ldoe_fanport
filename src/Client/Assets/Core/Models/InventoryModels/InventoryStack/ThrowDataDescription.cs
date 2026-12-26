// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.ThrowDataDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class ThrowDataDescription
    {
        // PORTED_RVA: 0x5d80f80
        public float ThrowMinDistance { get; }

        // PORTED_RVA: 0x5d80f88
        public float ThrowMaxDistance { get; }

        // PORTED_RVA: 0x5d80f90
        public float SneakThrowDistance { get; }

        // PORTED_RVA: 0x5d80f98
        public int ThrowAngle { get; }

        // PORTED_RVA: 0x5d80fa0
        public int SneakThrowAngle { get; }

        // PORTED_RVA: 0x5d80fa8
        public float PrepareThrowTime { get; }

        // PORTED_RVA: 0x5d80fb0
        public float ThrowingTime { get; }

        // PORTED_RVA: 0x5d80fb8
        public float SneakThrowingTime { get; }

        // PORTED_RVA: 0x5d80fc0
        public float TotalThrowTime { get; }

        // PORTED_RVA: 0x5d80fc8
        public float LifeTime { get; }

        // PORTED_RVA: 0x5d80fd0
        public string ThrowSound { get; }

        // PORTED_RVA: 0x5d80fd8
        public string GroundedSound { get; }

        // PORTED_RVA: 0x5d80fe0
        public bool ContactExplosion { get; }

        // PORTED_RVA: 0x5d7ddd8
        public ThrowDataDescription(IDictionary<string, object> descrNode)
        {
            ThrowMinDistance = descrNode.GetFloat("throw_min_distance", 0f);
            ThrowMaxDistance = descrNode.GetFloat("throw_max_distance", 0f);
            SneakThrowDistance = descrNode.GetFloat("sneak_throw_distance", 0f);
            ThrowAngle = descrNode.GetInt("throw_angle", 0);
            SneakThrowAngle = descrNode.GetInt("sneak_throw_angle", 0);
            PrepareThrowTime = descrNode.GetFloat("prepare_throw_time", 0f);
            ThrowingTime = descrNode.GetFloat("throwing_time", 0f);
            SneakThrowingTime = descrNode.GetFloat("sneak_throwing_time", 0f);
            TotalThrowTime = descrNode.GetFloat("total_throw_time", 0f);
            LifeTime = descrNode.GetFloat("life_time", 0f);
            ContactExplosion = descrNode.GetBool("contact_explosion", false);
            ThrowSound = descrNode.GetString("throw_sound", "");
            GroundedSound = descrNode.GetString("grounded_sound", "");
        }
    }
}
