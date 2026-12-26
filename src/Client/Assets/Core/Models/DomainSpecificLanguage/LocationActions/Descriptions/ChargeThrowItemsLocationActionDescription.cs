// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ChargeThrowItemsLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ChargeThrowItemsLocationActionDescription : AttackInMovementLocationActionDescription
    {
        public IPointOfInterest TargetPoint
        {
            // PORTED_RVA: 0x45d96ac
            get;
        }

        public string LocationObjectForThrowId
        {
            // PORTED_RVA: 0x45d96b4
            get;
        }

        public string PoolItemId
        {
            // PORTED_RVA: 0x45d96bc
            get;
        }

        public int ThrowItemsCount
        {
            // PORTED_RVA: 0x45d96c4
            get;
        }

        public float ThrowStartDistance
        {
            // PORTED_RVA: 0x45d96cc
            get;
        }

        public float ThrowDistanceStep
        {
            // PORTED_RVA: 0x45d96d4
            get;
        }

        public Vector2 ThrowForwardRandomRange
        {
            // PORTED_RVA: 0x45d96dc
            get;
        }

        public Vector2 ThrowSideDistanceRange
        {
            // PORTED_RVA: 0x45d96e4
            get;
        }

        public float SpeedCoeff
        {
            // PORTED_RVA: 0x45d96ec
            get;
        }

        public float AdditionalHeight
        {
            // PORTED_RVA: 0x45d96f4
            get;
        }

        public float TimeToThrowComplete
        {
            // PORTED_RVA: 0x45d96fc
            get;
        }

        public float StaggerTime
        {
            // PORTED_RVA: 0x45d9704
            get;
        }

        public bool StartLeft
        {
            // PORTED_RVA: 0x45d970c
            get;
        }

        // PORTED_RVA: 0x45d9714
        public ChargeThrowItemsLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TargetPoint = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("target_point"));
            LocationObjectForThrowId = descrNode.GetString("location_object_for_throw_id", string.Empty);
            PoolItemId = descrNode.GetString("pool_item_id", string.Empty);
            ThrowItemsCount = descrNode.GetInt("throw_items_count");
            ThrowStartDistance = descrNode.GetFloat("throw_start_distance");
            ThrowDistanceStep = descrNode.GetFloat("throw_distance_step", 1f);
            ThrowForwardRandomRange = ParseRange(descrNode.GetFloatList("throw_forward_random_range"), Vector2.zero);
            ThrowSideDistanceRange = ParseRange(descrNode.GetFloatList("throw_side_distance_range"), Vector2.zero);
            SpeedCoeff = descrNode.GetFloat("speed_coeff", 1f);
            AdditionalHeight = descrNode.GetFloat("additional_height", 1f);
            TimeToThrowComplete = descrNode.GetFloat("time_to_throw_complete");
            StaggerTime = descrNode.GetFloat("stagger_time");
            StartLeft = descrNode.GetBool("start_left", true);
        }

        // PORTED_RVA: 0x45d9a78
        private static Vector2 ParseRange(IReadOnlyList<float> rawRange, Vector2 defaultValue)
        {
            if (rawRange.Count < 2)
            {
                return defaultValue;
            }
            return new Vector2(Mathf.Min(rawRange[0], rawRange[1]), Mathf.Max(rawRange[0], rawRange[1]));
        }
    }
}
