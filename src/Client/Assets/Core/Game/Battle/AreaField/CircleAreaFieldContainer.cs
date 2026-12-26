// PORTED_CLASS: Assets.Core.Game.Battle.AreaField.CircleAreaFieldContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.Battle.AreaField
{
    public class CircleAreaFieldContainer : MonoBehaviour
    {
        public GameObject Root;
        public Transform Transform;
        [Space]
        public ScaleAnimation ScaleAnimation;
        [Space]
        public Transform CurrentCircleTransform;
        public Transform MaxCircleTransform;
        [Space]
        public List<Renderer> Renderers;
        public List<MeshFilter> Filters;

        // PORTED_RVA: 0x4c7d608
        public CircleAreaFieldContainer()
        {
        }
    }
}
