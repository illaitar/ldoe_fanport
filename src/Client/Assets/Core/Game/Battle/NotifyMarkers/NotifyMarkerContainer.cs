// PORTED_CLASS: Assets.Core.Game.Battle.NotifyMarkers.NotifyMarkerContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Any.Tween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.NotifyMarkers
{
    public class NotifyMarkerContainer : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        [Space]
        public GameObject Root;
        public Transform RootTransform;
        [Space]
        public FollowUi FollowUi;
        [Space]
        public Image ImageAttention;
        public CustomText TextLabel;
        [Space]
        public AlphaAnimation FadeAnimation;
        public Animation SwitchAnimation;

        // PORTED_RVA: 0x4a80024
        public NotifyMarkerContainer()
        {
        }
    }
}
