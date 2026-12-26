// PORTED_CLASS: Assets.Core.Any.HpHud.UiHpHudContainer
using Assets.Core.Any.Tween;
using Assets.Core.GameCache;
using TMPro;
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class UiHpHudContainer : SinglePoolItemController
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
        public Color DamageColor;
        public Color DamageCritColor;

        // PORTED_RVA: 0x534543c
        [field: SerializeField]
        public Color BoostDamageColor { get; private set; }

        // PORTED_RVA: 0x5345454
        [field: SerializeField]
        public Color BoostDamageCritColor { get; private set; }

        // PORTED_RVA: 0x534546c
        [field: SerializeField]
        public Color ReduceDamageColor { get; private set; }

        // PORTED_RVA: 0x5345484
        [field: SerializeField]
        public Color ReduceDamageCritColor { get; private set; }

        public Color DamageSelfColor;
        public Color DamageSelfCritColor;

        // PORTED_RVA: 0x534549c
        [field: SerializeField]
        public Color BoostDamageSelfColor { get; private set; }

        // PORTED_RVA: 0x53454c4
        [field: SerializeField]
        public Color BoostDamageSelfCritColor { get; private set; }

        // PORTED_RVA: 0x53454ec
        [field: SerializeField]
        public Color ReduceDamageSelfColor { get; private set; }

        // PORTED_RVA: 0x5345514
        [field: SerializeField]
        public Color ReduceDamageSelfCritColor { get; private set; }

        public Color HealColor;
        public Color NotifyColor;
        public Color MissColor;
        public Color QuestColor;

        [Space]
        public AnimationCurve CritAnimationPosition;
        public AnimationCurve CritAnimationScale;

        // PORTED_RVA: 0x53448f0
        public UiHpHudContainer()
        {
        }
    }
}
