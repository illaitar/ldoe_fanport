// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestViewAnimatorContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestViewAnimatorContainer : MonoBehaviour
    {
        public StateGameObject RootState;
        [Space]
        public Animator Animator;
        public AnimationClip TaskCompletedClip;
        public AnimationClip TaskFailedClip;
        [Space]
        public Localize CompletedTextLocalize;
        public Localize FailedTextLocalize;
        [Space]
        public AlphaAnimation TaskPanelFadeAnimation;
        public AlphaAnimation AnimationsContainerFadeAnimation;
        public ScaleAnimation AnimationsContainerScaleDownAnimation;

        // PORTED_RVA: 0x5c65da0
        public void SetAnimatorRootActive(bool isActive)
        {
            RootState.State = isActive ? 1 : 0;
        }

        // PORTED_RVA: 0x5c65eb0
        public void StopAllAnimation()
        {
            TaskPanelFadeAnimation.Stop();
            AnimationsContainerFadeAnimation.Stop();
        }

        // PORTED_RVA: 0x5c65ee0
        public QuestViewAnimatorContainer()
        {
        }
    }
}
