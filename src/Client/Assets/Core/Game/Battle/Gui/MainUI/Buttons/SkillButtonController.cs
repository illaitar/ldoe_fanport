// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SkillButtonController
using System.Collections;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SkillButtonController : UiSwithButtonController
    {
        private static readonly int ShowAnimationId;
        private static readonly int HideAnimationId;
        private Coroutine _animation;
        private float _animationDelay;

        // PORTED_RVA: 0x4d0a4c0
        public override string KeyId => "skill_button";

        // PORTED_RVA: 0x4d0abb8
        static SkillButtonController()
        {
            ShowAnimationId = Animator.StringToHash("Show");
            HideAnimationId = Animator.StringToHash("Hide");
        }

        // PORTED_RVA: 0x4d0a500
        protected override void OnInit()
        {
            DrawCurrentStateIcon();
            _animationDelay = Manager.References.ContentViews[KeyId].ParamsNode.GetFloat("glow_animation_time");
        }

        // PORTED_RVA: 0x4d0a5b8
        private void DrawCurrentStateIcon()
        {
            if (_buttonViewModel.CurrentState?.Item is SkillButtonModelState skillButtonModelState)
            {
                Container.PerkIcon.sprite = Manager.LoadManager.GetSprite(skillButtonModelState.IconId);
            }
        }

        // PORTED_RVA: 0x4d0a6fc
        protected override void OnSetButtonEnable(bool state)
        {
            if (!state)
            {
                StopAnimationIfExists();
                return;
            }

            _buttonViewModel.CallChangeState();
            DrawCurrentStateIcon();
            AnimateShow();
        }

        // PORTED_RVA: 0x4d0a7c8
        private void AnimateShow()
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            Container.Animator.SetTrigger(ShowAnimationId);
            _animation = StartCoroutine(StopGlowDelayed());
        }

        // PORTED_RVA: 0x4d0a8d4
        private IEnumerator StopGlowDelayed()
        {
            yield return new WaitForSeconds(_animationDelay);
            StopAnimationIfExists();
            Container.Animator.SetTrigger(HideAnimationId);
        }

        // PORTED_RVA: 0x4d0a890
        private void StopAnimationIfExists()
        {
            if (_animation != null)
            {
                StopCoroutine(_animation);
                _animation = null;
            }
        }

        // PORTED_RVA: 0x4d0a968
        protected override void OnDown(PointerEventData eventData)
        {
            base.OnDown(eventData);
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x4d0aa9c
        protected override void OnUp(PointerEventData eventData)
        {
            base.OnUp(eventData);
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x4d0abb0
        protected override void OnDispose()
        {
            StopAnimationIfExists();
        }

        // PORTED_RVA: 0x4d0abb4
        public SkillButtonController()
        {
        }
    }
}
