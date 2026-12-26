// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RectangleWeaponAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public abstract class RectangleWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float Radius
        {
            // PORTED_RVA: 0x45e1994
            get;
        }

        public float Distance
        {
            // PORTED_RVA: 0x45e199c
            get;
        }

        public string AttackSound
        {
            // PORTED_RVA: 0x45e19a4
            get;
        }

        public string CastSound
        {
            // PORTED_RVA: 0x45e19ac
            get;
        }

        public HashSet<string> Avatars
        {
            // PORTED_RVA: 0x45e19b4
            get;
        }

        public Bounds Bounds
        {
            // PORTED_RVA: 0x45e19bc
            get;
        }

        public bool UseLocationBounds
        {
            // PORTED_RVA: 0x45e19d0
            get;
        }

        public float FxTime
        {
            // PORTED_RVA: 0x45e19d8
            get;
        }

        // PORTED_RVA: 0x45d6784
        protected RectangleWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseLocationBounds = descrNode.GetBool("use_location_bounds");
            if (UseLocationBounds)
            {
                Bounds = new Bounds(Vector3.zero, Vector3.zero);
            }
            else
            {
                List<float> boundsList = descrNode.GetFloatList("bounds");
                Bounds = new Bounds(
                    new Vector3(boundsList[0] + boundsList[2] * 0.5f, 0f, boundsList[1] + boundsList[3] * 0.5f),
                    new Vector3(boundsList[2], 0f, boundsList[3]));
            }
            Radius = descrNode.GetFloat("radius");
            CastSound = descrNode.GetString("cast_sound", string.Empty);
            AttackSound = descrNode.GetString("attack_sound", string.Empty);
            Distance = descrNode.GetFloat("distance");
            FxTime = descrNode.GetFloat("fx_time");
            Avatars = descrNode.GetHashSetString("avatars");
        }
    }
}
