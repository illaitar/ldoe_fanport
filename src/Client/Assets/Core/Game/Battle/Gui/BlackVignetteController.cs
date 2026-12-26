// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BlackVignetteController
namespace Assets.Core.Game.Battle.Gui
{
    public class BlackVignetteController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.CanvasGroup Group;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.AlphaAnimation AlphaAnimation;

        // PORTED_RVA: 0x4c80544
        // PORTED_RVA: 0x4c805e0
        public event global::System.Action Finish;

        // PORTED_RVA: 0x4c8067c
        public void Play(float duration)
        {
            StopAndReset();
            AlphaAnimation.Duration = duration;
            Group.blocksRaycasts = true;
            AlphaAnimation.Play();
            // PORTED_RVA: 0x4c808c4
            AlphaAnimation.AddOnFinish(tween =>
            {
                Finish?.Invoke();
            });
        }

        // PORTED_RVA: 0x4c80790
        public void PlayInvert(float duration)
        {
            StopAndReset();
            AlphaAnimation.Play(true);
            AlphaAnimation.Duration = duration;
            Group.blocksRaycasts = true;
            // PORTED_RVA: 0x4c808e0
            AlphaAnimation.AddOnFinish(tween =>
            {
                Group.blocksRaycasts = false;
                Finish?.Invoke();
            });
            AlphaAnimation.PlayInvert();
        }

        // PORTED_RVA: 0x4c8075c
        public void StopAndReset()
        {
            Group.blocksRaycasts = false;
            AlphaAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x4c80888
        public void Stop()
        {
            Group.blocksRaycasts = false;
            AlphaAnimation.Stop();
        }

        // PORTED_RVA: 0x4c808bc
        public BlackVignetteController()
        {
        }
    }
}
