// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestViewContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestViewContainer : MonoBehaviour
    {
        public CustomText QuestName;
        public CustomText QuestDescription;
        public StateGameObject QuestDescriptionVisibilityState;
        [Space]
        public StateGameObject AnimatorRootState;
        public StateGroup QuestColorStateGroup;
        [Space]
        public Button QuestPanelButton;
        [Space]
        public StateGameObject BackgroundQuestCompletedVisibilityState;
        public StateGraphicColor BackgroundQuestCompletedColor;
        [Space]
        public AlphaAnimation QuestAnimationsBackgroundFadeAnimation;
        public AlphaAnimation QuestItemFadeAnimation;
        [SerializeField]
        public float TaskPanelFadeAnimationDuration = 0.4f;
        [SerializeField]
        public float QuestItemFadeAnimationDuration = 0.5f;
        [Space]
        public Localize CompletedTextLocalize;
        public Localize FailedTextLocalize;
        public AnimationClip QuestCompletedClip;
        public AnimationClip QuestFailedClip;
        public Animator Animator;
        [SerializeField]
        private UIElementObject _uIElementObject;

        private const int StateHidden = 0;
        private const int StateVisible = 1;

        // PORTED_RVA: 0x5c65ee8
        public void TriggerQuestDescriptionVisibility(bool isVisible)
        {
            QuestDescriptionVisibilityState.State = isVisible ? StateVisible : StateHidden;
        }

        // PORTED_RVA: 0x5c65b70
        public void SetQuestBackgroundActive(bool isActive)
        {
            BackgroundQuestCompletedVisibilityState.State = isActive ? StateVisible : StateHidden;
        }

        // PORTED_RVA: 0x5c65bb0
        public void ChangeQuestBackgroundColorState(bool completedSuccessfully)
        {
            BackgroundQuestCompletedColor.State = completedSuccessfully ? StateVisible : StateHidden;
        }

        // PORTED_RVA: 0x5c6525c
        public void StopAllAnimation()
        {
            QuestAnimationsBackgroundFadeAnimation.Stop();
            QuestItemFadeAnimation.Stop();
        }

        // PORTED_RVA: 0x5c65b90
        public void SetAnimatorRootActive(bool isVisible)
        {
            AnimatorRootState.State = isVisible ? StateVisible : StateHidden;
        }

        // PORTED_RVA: 0x5c65f08
        public void ChangeUIId(string id)
        {
            _uIElementObject.ChangeUIId(id);
        }

        // PORTED_RVA: 0x5c65f20
        public QuestViewContainer()
        {
        }
    }
}
