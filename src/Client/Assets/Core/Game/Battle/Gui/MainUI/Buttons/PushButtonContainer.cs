// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.PushButtonContainer
using System;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.InputModule;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class PushButtonContainer : MonoBehaviour
    {
        public Transform RootTransform;
        [Space]
        public Animator Animator;
        [Space]
        public SingleShortcutTip ShortcutTip;
        [Space]
        public CanvasGroup Group;
        [Space]
        public Image ActiveSprite;
        public Image InactiveSprite;
        [Space]
        public Image PerkIcon;
        [Space]
        public GameObject AutoTitle;
        public GameObject AutoIcon;
        [Space]
        public Image Cooldown;
        [Space]
        public CustomText ButtonText;
        public RotateAnimation RotateAnimation;
        public GameObject Root;

        // PORTED_RVA: 0x4d08124
        // PORTED_RVA: 0x4d081d4
        public event Action<bool> Changed;

        // PORTED_RVA: 0x4d08284
        private void OnEnable()
        {
            Changed?.Invoke(true);
        }

        // PORTED_RVA: 0x4d082a4
        private void OnDisable()
        {
            Changed?.Invoke(false);
        }

        // PORTED_RVA: 0x4d03f28
        public PushButtonContainer()
        {
        }
    }
}
