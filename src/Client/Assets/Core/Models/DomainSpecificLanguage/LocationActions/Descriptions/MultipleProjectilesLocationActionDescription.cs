// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.MultipleProjectilesLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class MultipleProjectilesLocationActionDescription : LocationActionDescriptionBase
    {
        public string LocationObjectId
        {
            // PORTED_RVA: 0x45dea08
            get;
        }

        public float LifeTime
        {
            // PORTED_RVA: 0x45dea10
            get;
        }

        public IAmount SegmentAngle
        {
            // PORTED_RVA: 0x45dea18
            get;
        }

        public IAmount ProjectilesCount
        {
            // PORTED_RVA: 0x45dea20
            get;
        }

        public IAmount StartDistanceFromOwner
        {
            // PORTED_RVA: 0x45dea28
            get;
        }

        public IAmount StartHeightFromOwner
        {
            // PORTED_RVA: 0x45dea30
            get;
        }

        public IAmount ProjectileSpeed
        {
            // PORTED_RVA: 0x45dea38
            get;
        }

        public bool ContactExplosion
        {
            // PORTED_RVA: 0x45dea40
            get;
        }

        public List<string> DestroyAfterContactProjectileLayers
        {
            // PORTED_RVA: 0x45dea48
            get;
        }

        public bool NeedControlDefaultState
        {
            // PORTED_RVA: 0x45dea50
            get;
        }

        public bool ActivateDefaultStateByTime
        {
            // PORTED_RVA: 0x45dea58
            get;
        }

        public float ActivateDefaultStateTime
        {
            // PORTED_RVA: 0x45dea60
            get;
        }

        // PORTED_RVA: 0x45dea68
        public MultipleProjectilesLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationObjectId = descrNode.GetString("location_object_id", string.Empty);
            LifeTime = descrNode.GetFloat("life_time");
            SegmentAngle = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("segment_angle"));
            ProjectilesCount = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("projectiles_count"));
            StartDistanceFromOwner = BuildTypedDescription<IAmount>(descrNode.GetValue("start_distance_from_owner", 1));
            StartHeightFromOwner = BuildTypedDescription<IAmount>(descrNode.GetValue("start_height_from_owner", 1));
            ProjectileSpeed = BuildTypedDescription<IAmount>(descrNode.GetValue("projectile_speed", 1));
            ContactExplosion = descrNode.GetBool("contact_explosion", true);
            DestroyAfterContactProjectileLayers = descrNode.GetStringList("destroy_projectile_layers", new List<string> { "Obstacle" });
            NeedControlDefaultState = descrNode.GetBool("need_control_default_state");
            ActivateDefaultStateByTime = descrNode.ContainsKey("activate_default_state_time");
            ActivateDefaultStateTime = descrNode.GetFloat("activate_default_state_time");
        }
    }
}
