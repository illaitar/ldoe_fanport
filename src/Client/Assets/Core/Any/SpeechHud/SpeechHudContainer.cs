// PORTED_CLASS: Assets.Core.Any.SpeechHud.SpeechHudContainer
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using TMPro;
using UnityEngine;

namespace Assets.Core.Any.SpeechHud
{
    public class SpeechHudContainer : SinglePoolItemController
    {
        [Space]
        public CanvasGroup Group;

        [Space]
        public CustomText Label;

        [Space]
        public Transform TweenTransform;

        [Space]
        public AlphaAnimation AlphaAnimation;

        [Space]
        public Color GoodColor;
        public Color BadColor;
        public Color NeutralColor;

        // PORTED_RVA: 0x533fe78
        public SpeechHudContainer()
        {
        }
    }
}
