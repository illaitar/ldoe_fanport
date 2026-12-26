// PORTED_CLASS: Assets.Core.Any.NotifyHud.UiNotifyHudContainer
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using TMPro;
using UnityEngine;

namespace Assets.Core.Any.NotifyHud
{
    public class UiNotifyHudContainer : SinglePoolItemController
    {
        [Space]
        public CanvasGroup Group;

        [Space]
        public CustomText Label;

        [Space]
        public Transform TweenTransform;

        [Space]
        public ScaleAnimation TweenScale;
        public LineAnimation TweenPosition;

        [Space]
        public Color BadColor;
        public Color NeutralColor;

        [Space]
        public Vector3 Offset = new Vector3(0f, 100f, 0f);

        [Space]
        public float AlphaDelay = 0.1f;

        // PORTED_RVA: 0x5341a48
        public UiNotifyHudContainer()
        {
        }
    }
}
