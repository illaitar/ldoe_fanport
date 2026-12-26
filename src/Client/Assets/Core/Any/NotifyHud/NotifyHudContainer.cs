// PORTED_CLASS: Assets.Core.Any.NotifyHud.NotifyHudContainer
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using TMPro;
using UnityEngine;

namespace Assets.Core.Any.NotifyHud
{
    public class NotifyHudContainer : SinglePoolItemController
    {
        [Space]
        public CanvasGroup Group;

        [Space]
        public CustomText Label;

        [Space]
        public AlphaAnimation AlphaAnimation;

        [Space]
        public Color BadColor;
        public Color NeutralColor;

        // PORTED_RVA: 0x534181c
        public NotifyHudContainer()
        {
        }
    }
}
